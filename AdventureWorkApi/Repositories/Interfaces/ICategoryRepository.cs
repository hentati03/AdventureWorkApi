using AdventureWorkApi.Models.Oltp;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface ICategoryRepository
{
    // Categories
    Task<IEnumerable<ProductCategory>> GetAllCategoriesAsync();
    Task<ProductCategory?> GetCategoryByIdAsync(int id);
    Task<ProductCategory> CreateCategoryAsync(ProductCategory category);
    Task UpdateCategoryAsync(ProductCategory category);
    Task DeleteCategoryAsync(int id);

    // Subcategories
    Task<IEnumerable<ProductSubcategory>> GetAllSubcategoriesAsync();
    Task<ProductSubcategory?> GetSubcategoryByIdAsync(int id);
    Task<ProductSubcategory> CreateSubcategoryAsync(ProductSubcategory subcategory);
    Task UpdateSubcategoryAsync(ProductSubcategory subcategory);
    Task DeleteSubcategoryAsync(int id);
}
