using System.Security.Claims;
using AdventureWorkApi.DTOs;
using AdventureWorkApi.DTOs.Orders;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public OrdersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get all orders — Admin only
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var (items, totalCount) = await _unitOfWork.Orders.GetAllAsync(page, pageSize);
        return Ok(new PagedResult<OrderDto>
        {
            Data = items.Select(MapToDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    /// <summary>
    /// Get current client's orders — Client only
    /// </summary>
    [HttpGet("my")]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> GetMyOrders()
    {
        var personId = GetCurrentPersonId();
        var orders = await _unitOfWork.Orders.GetByCustomerPersonIdAsync(personId);
        var dtos = orders.Select(MapToDto);
        return Ok(dtos);
    }

    /// <summary>
    /// Get order by ID — Admin sees all, Client can only see own
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            return NotFound(new { message = "Order not found." });

        // If Client, verify the order belongs to them
        if (User.IsInRole("Client"))
        {
            var personId = GetCurrentPersonId();
            if (order.Customer?.PersonId != personId)
                return Forbid();
        }

        return Ok(MapToDto(order));
    }

    /// <summary>
    /// Place a new order — Client only
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        var personId = GetCurrentPersonId();

        // Find the Customer record directly by PersonId
        var customer = await _unitOfWork.Customers.GetByPersonIdAsync(personId);
        if (customer == null)
            return BadRequest(new { message = "No customer record found for this user." });

        // Resolve address — try user's own address first, then fall back to AdventureWorks default (AddressId = 1)
        var addressId = await _unitOfWork.Auth.GetAddressIdAsync(personId) ?? 1;
        var billToAddressId = dto.BillToAddressId ?? addressId;
        var shipToAddressId = dto.ShipToAddressId ?? addressId;

        // Build order header
        var order = new SalesOrderHeader
        {
            CustomerId = customer.CustomerId,
            OrderDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            Status = 1,
            OnlineOrderFlag = true,
            BillToAddressId = billToAddressId,
            ShipToAddressId = shipToAddressId,
            ShipMethodId = dto.ShipMethodId,
            Comment = dto.Comment,
            SubTotal = 0,
            TaxAmt = 0,
            Freight = 0,
            Rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.Now
        };

        // Build order details
        foreach (var item in dto.OrderDetails)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null)
                return BadRequest(new { message = $"Product {item.ProductId} not found." });

            // Resolve a valid (SpecialOfferId, ProductId) pair from SpecialOfferProduct.
            // SalesOrderDetail has a FK to Sales.SpecialOfferProduct — the pair must exist.
            var specialOffer = await _unitOfWork.Orders.GetSpecialOfferForProductAsync(item.ProductId);
            if (specialOffer == null)
                return BadRequest(new { message = $"Product {item.ProductId} ({product.Name}) is not available for ordering." });

            order.SalesOrderDetails.Add(new SalesOrderDetail
            {
                ProductId = item.ProductId,
                OrderQty = item.OrderQty,
                UnitPrice = product.ListPrice,
                UnitPriceDiscount = 0,
                SpecialOfferId = specialOffer.SpecialOfferId,
                Rowguid = Guid.NewGuid(),
                ModifiedDate = DateTime.Now
            });
        }

        var created = await _unitOfWork.Orders.CreateAsync(order);
        return CreatedAtAction(nameof(GetById), new { id = created.SalesOrderId }, MapToDto(created));
    }

    private int GetCurrentPersonId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return int.Parse(claim!.Value);
    }

    private static OrderDto MapToDto(SalesOrderHeader o) => new()
    {
        SalesOrderId = o.SalesOrderId,
        SalesOrderNumber = o.SalesOrderNumber,
        OrderDate = o.OrderDate,
        DueDate = o.DueDate,
        ShipDate = o.ShipDate,
        Status = o.Status,
        SubTotal = o.SubTotal,
        TaxAmt = o.TaxAmt,
        Freight = o.Freight,
        TotalDue = o.TotalDue,
        Comment = o.Comment,
        OrderDetails = o.SalesOrderDetails.Select(d => new OrderDetailDto
        {
            SalesOrderDetailId = d.SalesOrderDetailId,
            ProductId = d.ProductId,
            ProductName = null, // Not loaded via Include for performance
            OrderQty = d.OrderQty,
            UnitPrice = d.UnitPrice,
            LineTotal = d.LineTotal
        }).ToList()
    };
}
