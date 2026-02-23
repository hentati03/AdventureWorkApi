namespace AdventureWorkApi.DTOs.Customers;

public class CustomerDto
{
    public int CustomerId { get; set; }
    public string AccountNumber { get; set; } = null!;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? StoreName { get; set; }
    public int? TerritoryId { get; set; }
}
