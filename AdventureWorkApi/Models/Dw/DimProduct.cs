using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimProduct
{
    public int ProductKey { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string ProductNumber { get; set; } = null!;

    public string? Color { get; set; }

    public decimal StandardCost { get; set; }

    public decimal ListPrice { get; set; }

    public string? ProductLine { get; set; }

    public string? Class { get; set; }

    public string? Style { get; set; }

    public int? ProductSubcategoryKey { get; set; }

    public string? SubcategoryName { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<FactInternetSale> FactInternetSales { get; set; } = new List<FactInternetSale>();

    public virtual DimProductSubcategory? ProductSubcategoryKeyNavigation { get; set; }
}
