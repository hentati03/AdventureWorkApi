namespace AdventureWorkApi.DTOs.Orders;

public class OrderDto
{
    public int SalesOrderId { get; set; }
    public string SalesOrderNumber { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ShipDate { get; set; }
    public byte Status { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmt { get; set; }
    public decimal Freight { get; set; }
    public decimal TotalDue { get; set; }
    public string? Comment { get; set; }
    public List<OrderDetailDto> OrderDetails { get; set; } = [];
}

public class OrderDetailDto
{
    public int SalesOrderDetailId { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public short OrderQty { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
