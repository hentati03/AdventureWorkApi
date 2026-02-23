using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimProductCategory
{
    public int ProductCategoryKey { get; set; }

    public int ProductCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<DimProductSubcategory> DimProductSubcategories { get; set; } = new List<DimProductSubcategory>();
}
