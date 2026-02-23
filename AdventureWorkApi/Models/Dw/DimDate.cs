using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Dw;

public partial class DimDate
{
    public int DateKey { get; set; }

    public DateOnly FullDate { get; set; }

    public byte DayOfWeek { get; set; }

    public string DayName { get; set; } = null!;

    public byte DayOfMonth { get; set; }

    public short DayOfYear { get; set; }

    public byte WeekOfYear { get; set; }

    public byte MonthNumber { get; set; }

    public string MonthName { get; set; } = null!;

    public byte Quarter { get; set; }

    public string QuarterName { get; set; } = null!;

    public short Year { get; set; }

    public bool IsWeekend { get; set; }

    public virtual ICollection<FactInternetSale> FactInternetSaleDueDateKeyNavigations { get; set; } = new List<FactInternetSale>();

    public virtual ICollection<FactInternetSale> FactInternetSaleOrderDateKeyNavigations { get; set; } = new List<FactInternetSale>();

    public virtual ICollection<FactInternetSale> FactInternetSaleShipDateKeyNavigations { get; set; } = new List<FactInternetSale>();
}
