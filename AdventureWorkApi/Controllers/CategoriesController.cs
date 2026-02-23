using AdventureWorkApi.DTOs.Categories;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // ===================== CATEGORIES =====================

    /// <summary>
    /// Get all categories with their subcategories
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _unitOfWork.Categories.GetAllCategoriesAsync();
        var dtos = categories.Select(c => new CategoryDto
        {
            ProductCategoryId = c.ProductCategoryId,
            Name = c.Name,
            Subcategories = c.ProductSubcategories.Select(sc => new SubcategoryDto
            {
                ProductSubcategoryId = sc.ProductSubcategoryId,
                Name = sc.Name,
                ProductCategoryId = sc.ProductCategoryId
            }).ToList()
        });
        return Ok(dtos);
    }

    /// <summary>
    /// Get category by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var c = await _unitOfWork.Categories.GetCategoryByIdAsync(id);
        if (c == null) return NotFound(new { message = "Category not found." });

        return Ok(new CategoryDto
        {
            ProductCategoryId = c.ProductCategoryId,
            Name = c.Name,
            Subcategories = c.ProductSubcategories.Select(sc => new SubcategoryDto
            {
                ProductSubcategoryId = sc.ProductSubcategoryId,
                Name = sc.Name,
                ProductCategoryId = sc.ProductCategoryId
            }).ToList()
        });
    }

    /// <summary>
    /// Create a new category — Admin only
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto dto)
    {
        var category = new ProductCategory
        {
            Name = dto.Name,
            Rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.Now
        };
        var created = await _unitOfWork.Categories.CreateCategoryAsync(category);
        return CreatedAtAction(nameof(GetCategoryById), new { id = created.ProductCategoryId },
            new CategoryDto
            {
                ProductCategoryId = created.ProductCategoryId,
                Name = created.Name
            });
    }

    /// <summary>
    /// Update a category — Admin only
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryCreateDto dto)
    {
        var category = await _unitOfWork.Categories.GetCategoryByIdAsync(id);
        if (category == null) return NotFound(new { message = "Category not found." });

        category.Name = dto.Name;
        category.ModifiedDate = DateTime.Now;

        await _unitOfWork.Categories.UpdateCategoryAsync(category);
        return Ok(new CategoryDto
        {
            ProductCategoryId = category.ProductCategoryId,
            Name = category.Name
        });
    }

    /// <summary>
    /// Delete a category — Admin only
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _unitOfWork.Categories.GetCategoryByIdAsync(id);
        if (category == null) return NotFound(new { message = "Category not found." });

        await _unitOfWork.Categories.DeleteCategoryAsync(id);
        return NoContent();
    }

    // ===================== SUBCATEGORIES =====================

    /// <summary>
    /// Get all subcategories
    /// </summary>
    [HttpGet("subcategories")]
    [Authorize(Roles = "Admin,Client")]
    public async Task<IActionResult> GetAllSubcategories()
    {
        var subs = await _unitOfWork.Categories.GetAllSubcategoriesAsync();
        var dtos = subs.Select(sc => new SubcategoryDto
        {
            ProductSubcategoryId = sc.ProductSubcategoryId,
            Name = sc.Name,
            ProductCategoryId = sc.ProductCategoryId
        });
        return Ok(dtos);
    }

    /// <summary>
    /// Create a new subcategory — Admin only
    /// </summary>
    [HttpPost("subcategories")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateSubcategory([FromBody] SubcategoryCreateDto dto)
    {
        var subcategory = new ProductSubcategory
        {
            Name = dto.Name,
            ProductCategoryId = dto.ProductCategoryId,
            Rowguid = Guid.NewGuid(),
            ModifiedDate = DateTime.Now
        };
        var created = await _unitOfWork.Categories.CreateSubcategoryAsync(subcategory);
        return Ok(new SubcategoryDto
        {
            ProductSubcategoryId = created.ProductSubcategoryId,
            Name = created.Name,
            ProductCategoryId = created.ProductCategoryId
        });
    }

    /// <summary>
    /// Update a subcategory — Admin only
    /// </summary>
    [HttpPut("subcategories/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSubcategory(int id, [FromBody] SubcategoryCreateDto dto)
    {
        var sub = await _unitOfWork.Categories.GetSubcategoryByIdAsync(id);
        if (sub == null) return NotFound(new { message = "Subcategory not found." });

        sub.Name = dto.Name;
        sub.ProductCategoryId = dto.ProductCategoryId;
        sub.ModifiedDate = DateTime.Now;

        await _unitOfWork.Categories.UpdateSubcategoryAsync(sub);
        return Ok(new SubcategoryDto
        {
            ProductSubcategoryId = sub.ProductSubcategoryId,
            Name = sub.Name,
            ProductCategoryId = sub.ProductCategoryId
        });
    }

    /// <summary>
    /// Delete a subcategory — Admin only
    /// </summary>
    [HttpDelete("subcategories/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSubcategory(int id)
    {
        var sub = await _unitOfWork.Categories.GetSubcategoryByIdAsync(id);
        if (sub == null) return NotFound(new { message = "Subcategory not found." });

        await _unitOfWork.Categories.DeleteSubcategoryAsync(id);
        return NoContent();
    }
}
