using AdventureWorkApi.DTOs;
using AdventureWorkApi.DTOs.Customers;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomersController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get all customers — Admin only
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string search = "")
    {
        var (items, totalCount) = await _unitOfWork.Customers.GetAllAsync(page, pageSize, search);

        var dtos = items.Select(c => new CustomerDto
        {
            CustomerId = c.CustomerId,
            AccountNumber = c.AccountNumber,
            FirstName = c.Person?.FirstName,
            LastName = c.Person?.LastName,
            Email = c.Person?.EmailAddresses.FirstOrDefault()?.EmailAddress1,
            StoreName = c.Store?.Name,
            TerritoryId = c.TerritoryId
        });

        return Ok(new PagedResult<CustomerDto>
        {
            Data = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    /// <summary>
    /// Get customer by ID — Admin only
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _unitOfWork.Customers.GetByIdAsync(id);
        if (c == null)
            return NotFound(new { message = "Customer not found." });

        return Ok(new CustomerDto
        {
            CustomerId = c.CustomerId,
            AccountNumber = c.AccountNumber,
            FirstName = c.Person?.FirstName,
            LastName = c.Person?.LastName,
            Email = c.Person?.EmailAddresses.FirstOrDefault()?.EmailAddress1,
            StoreName = c.Store?.Name,
            TerritoryId = c.TerritoryId
        });
    }
}
