using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimGeography
{
    public int GeographyKey { get; set; }

    public string City { get; set; } = null!;

    public string StateProvinceName { get; set; } = null!;

    public string StateProvinceCode { get; set; } = null!;

    public string CountryRegionCode { get; set; } = null!;

    public string CountryRegionName { get; set; } = null!;

    public virtual ICollection<DimCustomer> DimCustomers { get; set; } = new List<DimCustomer>();
}
