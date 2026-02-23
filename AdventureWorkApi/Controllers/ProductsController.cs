using AdventureWorkApi.DTOs;
using AdventureWorkApi.DTOs.Products;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get all products — both Admin and Client can browse
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string search = "")
    {
        var (items, totalCount) = await _unitOfWork.Products.GetAllAsync(page, pageSize, search);
        return Ok(new PagedResult<ProductDto>
        {
            Data = items.Select(MapToDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(MapToDto(product));
    }

    /// <summary>
    /// Create a new product — Admin only
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            ProductNumber = dto.ProductNumber,
            Color = dto.Color,
            ListPrice = dto.ListPrice,
            StandardCost = dto.StandardCost,
            Size = dto.Size,
            Weight = dto.Weight,
            ProductLine = dto.ProductLine,
            Class = dto.Class,
            Style = dto.Style,
            ProductSubcategoryId = dto.ProductSubcategoryId,
            SafetyStockLevel = dto.SafetyStockLevel,
            ReorderPoint = dto.ReorderPoint,
            DaysToManufacture = dto.DaysToManufacture,
            SellStartDate = dto.SellStartDate,
            SellEndDate = dto.SellEndDate,
            Rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.Now
        };

        var created = await _unitOfWork.Products.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, MapToDto(created));
    }

    /// <summary>
    /// Update an existing product — Admin only
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound(new { message = "Product not found." });

        product.Name = dto.Name;
        product.ProductNumber = dto.ProductNumber;
        product.Color = dto.Color;
        product.ListPrice = dto.ListPrice;
        product.StandardCost = dto.StandardCost;
        product.Size = dto.Size;
        product.Weight = dto.Weight;
        product.ProductLine = dto.ProductLine;
        product.Class = dto.Class;
        product.Style = dto.Style;
        product.ProductSubcategoryId = dto.ProductSubcategoryId;
        product.SafetyStockLevel = dto.SafetyStockLevel;
        product.ReorderPoint = dto.ReorderPoint;
        product.SellStartDate = dto.SellStartDate;
        product.SellEndDate = dto.SellEndDate;
        product.ModifiedDate = DateTime.Now;

        await _unitOfWork.Products.UpdateAsync(product);
        return Ok(MapToDto(product));
    }

    /// <summary>
    /// Delete a product — Admin only
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return NotFound(new { message = "Product not found." });

        await _unitOfWork.Products.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Get products by category ID — paginated
    /// </summary>
    [HttpGet("category/{categoryId}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetByCategory(int categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetByCategoryAsync(categoryId, page, pageSize);
        return Ok(new PagedResult<ProductDto>
        {
            Data = items.Select(MapToDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    /// <summary>
    /// Get products by subcategory ID — paginated
    /// </summary>
    [HttpGet("subcategory/{subcategoryId}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetBySubcategory(int subcategoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetBySubcategoryAsync(subcategoryId, page, pageSize);
        return Ok(new PagedResult<ProductDto>
        {
            Data = items.Select(MapToDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        ProductId = p.ProductId,
        Name = p.Name,
        ProductNumber = p.ProductNumber,
        Color = p.Color,
        ListPrice = p.ListPrice,
        StandardCost = p.StandardCost,
        Size = p.Size,
        Weight = p.Weight,
        ProductLine = p.ProductLine,
        Class = p.Class,
        Style = p.Style,
        SubcategoryName = p.ProductSubcategory?.Name,
        CategoryName = p.ProductSubcategory?.ProductCategory?.Name,
        SellStartDate = p.SellStartDate,
        SellEndDate = p.SellEndDate
    };
}
