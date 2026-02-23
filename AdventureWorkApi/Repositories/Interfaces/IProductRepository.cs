using AdventureWorkApi.Models.Oltp;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface IProductRepository
{
    Task<(IEnumerable<Product> Items, int TotalCount)> GetAllAsync(int page, int pageSize, string search = "");
    Task<(IEnumerable<Product> Items, int TotalCount)> GetByCategoryAsync(int categoryId, int page, int pageSize);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetBySubcategoryAsync(int subcategoryId, int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
