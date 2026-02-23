namespace AdventureWorkApi.DTOs.Categories;

public class CategoryCreateDto
{
    public string Name { get; set; } = null!;
}

public class SubcategoryCreateDto
{
    public string Name { get; set; } = null!;
    public int ProductCategoryId { get; set; }
}
