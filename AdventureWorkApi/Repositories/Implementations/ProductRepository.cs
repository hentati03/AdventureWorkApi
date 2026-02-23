using AdventureWorkApi.Data;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    private readonly OltpDbContext _context;

    public ProductRepository(OltpDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetAllAsync(int page, int pageSize, string search = "")
    {
        var query = _context.Products
            .Include(p => p.ProductSubcategory)
                .ThenInclude(sc => sc!.ProductCategory)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.ProductNumber.ToLower().Contains(term) ||
                (p.Color != null && p.Color.ToLower().Contains(term)) ||
                (p.ProductSubcategory != null && p.ProductSubcategory.Name.ToLower().Contains(term)) ||
                (p.ProductSubcategory != null && p.ProductSubcategory.ProductCategory != null &&
                 p.ProductSubcategory.ProductCategory.Name.ToLower().Contains(term))
            );
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.ProductId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.ProductSubcategory)
                .ThenInclude(sc => sc!.ProductCategory)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetByCategoryAsync(int categoryId, int page, int pageSize)
    {
        var query = _context.Products
            .Include(p => p.ProductSubcategory)
                .ThenInclude(sc => sc!.ProductCategory)
            .Where(p => p.ProductSubcategory != null
                && p.ProductSubcategory.ProductCategoryId == categoryId)
            .AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetBySubcategoryAsync(int subcategoryId, int page, int pageSize)
    {
        var query = _context.Products
            .Include(p => p.ProductSubcategory)
                .ThenInclude(sc => sc!.ProductCategory)
            .Where(p => p.ProductSubcategoryId == subcategoryId)
            .AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
