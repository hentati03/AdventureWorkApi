using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class FactInternetSale
{
    public int SalesOrderId { get; set; }

    public int SalesOrderDetailId { get; set; }

    public int CustomerKey { get; set; }

    public int ProductKey { get; set; }

    public int OrderDateKey { get; set; }

    public int DueDateKey { get; set; }

    public int? ShipDateKey { get; set; }

    public int? SalesTerritoryKey { get; set; }

    public short OrderQuantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal UnitPriceDiscount { get; set; }

    public decimal SalesAmount { get; set; }

    public decimal TotalProductCost { get; set; }

    public decimal TaxAmt { get; set; }

    public decimal Freight { get; set; }

    public decimal TotalDue { get; set; }

    public virtual DimCustomer CustomerKeyNavigation { get; set; } = null!;

    public virtual DimDate DueDateKeyNavigation { get; set; } = null!;

    public virtual DimDate OrderDateKeyNavigation { get; set; } = null!;

    public virtual DimProduct ProductKeyNavigation { get; set; } = null!;

    public virtual DimSalesTerritory? SalesTerritoryKeyNavigation { get; set; }

    public virtual DimDate? ShipDateKeyNavigation { get; set; }
}
