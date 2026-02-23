namespace AdventureWorkApi.DTOs.Products;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public string ProductNumber { get; set; } = null!;
    public string? Color { get; set; }
    public decimal ListPrice { get; set; }
    public decimal StandardCost { get; set; }
    public string? Size { get; set; }
    public decimal? Weight { get; set; }
    public string? ProductLine { get; set; }
    public string? Class { get; set; }
    public string? Style { get; set; }
    public string? SubcategoryName { get; set; }
    public string? CategoryName { get; set; }
    public DateTime SellStartDate { get; set; }
    public DateTime? SellEndDate { get; set; }
}
