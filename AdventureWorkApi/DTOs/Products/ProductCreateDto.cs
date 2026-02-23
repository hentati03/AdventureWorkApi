namespace AdventureWorkApi.DTOs.Products;

public class ProductCreateDto
{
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
    public int? ProductSubcategoryId { get; set; }
    public short SafetyStockLevel { get; set; } = 100;
    public short ReorderPoint { get; set; } = 75;
    public int DaysToManufacture { get; set; } = 0;
    public DateTime SellStartDate { get; set; }
    public DateTime? SellEndDate { get; set; }
}
