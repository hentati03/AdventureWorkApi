using AdventureWorkApi.Data;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly OltpDbContext _context;

    public CategoryRepository(OltpDbContext context)
    {
        _context = context;
    }

    // --- Categories ---

    public async Task<IEnumerable<ProductCategory>> GetAllCategoriesAsync()
    {
        return await _context.ProductCategories
            .Include(c => c.ProductSubcategories)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ProductCategory?> GetCategoryByIdAsync(int id)
    {
        return await _context.ProductCategories
            .Include(c => c.ProductSubcategories)
            .FirstOrDefaultAsync(c => c.ProductCategoryId == id);
    }

    public async Task<ProductCategory> CreateCategoryAsync(ProductCategory category)
    {
        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task UpdateCategoryAsync(ProductCategory category)
    {
        _context.ProductCategories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await _context.ProductCategories.FindAsync(id);
        if (category != null)
        {
            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }

    // --- Subcategories ---

    public async Task<IEnumerable<ProductSubcategory>> GetAllSubcategoriesAsync()
    {
        return await _context.ProductSubcategories
            .Include(sc => sc.ProductCategory)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ProductSubcategory?> GetSubcategoryByIdAsync(int id)
    {
        return await _context.ProductSubcategories
            .Include(sc => sc.ProductCategory)
            .FirstOrDefaultAsync(sc => sc.ProductSubcategoryId == id);
    }

    public async Task<ProductSubcategory> CreateSubcategoryAsync(ProductSubcategory subcategory)
    {
        _context.ProductSubcategories.Add(subcategory);
        await _context.SaveChangesAsync();
        return subcategory;
    }

    public async Task UpdateSubcategoryAsync(ProductSubcategory subcategory)
    {
        _context.ProductSubcategories.Update(subcategory);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSubcategoryAsync(int id)
    {
        var subcategory = await _context.ProductSubcategories.FindAsync(id);
        if (subcategory != null)
        {
            _context.ProductSubcategories.Remove(subcategory);
            await _context.SaveChangesAsync();
        }
    }
}
