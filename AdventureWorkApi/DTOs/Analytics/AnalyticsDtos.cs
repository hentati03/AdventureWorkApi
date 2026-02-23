namespace AdventureWorkApi.DTOs.Analytics;

public class SalesByPeriodDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = null!;
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
}

public class SalesByProductDto
{
    public string CategoryName { get; set; } = null!;
    public decimal TotalRevenue { get; set; }
    public int TotalQuantity { get; set; }
}

public class SalesByCustomerDto
{
    public string CustomerName { get; set; } = null!;
    public string? Email { get; set; }
    public decimal TotalSales { get; set; }
    public int OrderCount { get; set; }
}

public class KpiDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int UniqueCustomers { get; set; }
    public decimal GrossProfitMargin { get; set; }
    public decimal AvgOrderValue { get; set; }
    public string BestSellingProduct { get; set; } = null!;
}
