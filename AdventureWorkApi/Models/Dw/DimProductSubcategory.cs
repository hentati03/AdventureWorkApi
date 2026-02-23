using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimProductSubcategory
{
    public int ProductSubcategoryKey { get; set; }

    public int ProductSubcategoryId { get; set; }

    public string SubcategoryName { get; set; } = null!;

    public int ProductCategoryKey { get; set; }

    public virtual ICollection<DimProduct> DimProducts { get; set; } = new List<DimProduct>();

    public virtual DimProductCategory ProductCategoryKeyNavigation { get; set; } = null!;
}
