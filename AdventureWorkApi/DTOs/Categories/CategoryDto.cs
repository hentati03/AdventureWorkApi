namespace AdventureWorkApi.DTOs.Categories;

public class CategoryDto
{
    public int ProductCategoryId { get; set; }
    public string Name { get; set; } = null!;
    public List<SubcategoryDto> Subcategories { get; set; } = [];
}

public class SubcategoryDto
{
    public int ProductSubcategoryId { get; set; }
    public string Name { get; set; } = null!;
    public int ProductCategoryId { get; set; }
}
