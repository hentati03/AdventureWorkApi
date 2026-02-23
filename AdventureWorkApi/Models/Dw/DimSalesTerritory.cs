using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimSalesTerritory
{
    public int SalesTerritoryKey { get; set; }

    public int TerritoryId { get; set; }

    public string TerritoryName { get; set; } = null!;

    public string CountryRegionCode { get; set; } = null!;

    public string TerritoryGroup { get; set; } = null!;

    public virtual ICollection<FactInternetSale> FactInternetSales { get; set; } = new List<FactInternetSale>();
}
