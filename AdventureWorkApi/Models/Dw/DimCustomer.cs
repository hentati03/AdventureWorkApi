using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimCustomer
{
    public int CustomerKey { get; set; }

    public int CustomerId { get; set; }

    public int? PersonId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public string? FullName { get; set; }

    public string? EmailAddress { get; set; }

    public int? GeographyKey { get; set; }

    public virtual ICollection<FactInternetSale> FactInternetSales { get; set; } = new List<FactInternetSale>();

    public virtual DimGeography? GeographyKeyNavigation { get; set; }
}
