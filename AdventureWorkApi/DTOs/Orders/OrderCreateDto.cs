namespace AdventureWorkApi.DTOs.Orders;

public class OrderCreateDto
{
    public int? BillToAddressId { get; set; }  // optional — resolved from user's address if null
    public int? ShipToAddressId { get; set; }  // optional — resolved from user's address if null
    public int ShipMethodId { get; set; } = 1;
    public string? Comment { get; set; }
    public List<OrderDetailCreateDto> OrderDetails { get; set; } = [];
}

public class OrderDetailCreateDto
{
    public int ProductId { get; set; }
    public short OrderQty { get; set; }
}
