using AdventureWorkApi.Data;
using AdventureWorkApi.DTOs.Analytics;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly DwDbContext _context;

    public AnalyticsRepository(DwDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SalesByPeriodDto>> GetSalesByPeriodAsync(int year)
    {
        return await _context.FactInternetSales
            .Include(f => f.OrderDateKeyNavigation)
            .Where(f => f.OrderDateKeyNavigation.Year == year)
            .GroupBy(f => new
            {
                f.OrderDateKeyNavigation.Year,
                f.OrderDateKeyNavigation.MonthNumber,
                f.OrderDateKeyNavigation.MonthName
            })
            .Select(g => new SalesByPeriodDto
            {
                Year = g.Key.Year,
                Month = g.Key.MonthNumber,
                MonthName = g.Key.MonthName,
                TotalSales = g.Sum(x => x.SalesAmount),
                OrderCount = g.Count()
            })
            .OrderBy(x => x.Month)
            .ToListAsync();
    }

    public async Task<IEnumerable<SalesByProductDto>> GetSalesByProductAsync()
    {
        return await _context.FactInternetSales
            .Include(f => f.ProductKeyNavigation)
            .GroupBy(f => f.ProductKeyNavigation.CategoryName ?? "Unknown")
            .Select(g => new SalesByProductDto
            {
                CategoryName = g.Key,
                TotalRevenue = g.Sum(x => x.SalesAmount),
                TotalQuantity = g.Sum(x => x.OrderQuantity)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();
    }

    public async Task<IEnumerable<SalesByCustomerDto>> GetTopCustomersAsync(int top = 20)
    {
        return await _context.FactInternetSales
            .Include(f => f.CustomerKeyNavigation)
            .GroupBy(f => new
            {
                f.CustomerKeyNavigation.FullName,
                f.CustomerKeyNavigation.EmailAddress
            })
            .Select(g => new SalesByCustomerDto
            {
                CustomerName = g.Key.FullName ?? "Unknown",
                Email = g.Key.EmailAddress,
                TotalSales = g.Sum(x => x.SalesAmount),
                OrderCount = g.Count()
            })
            .OrderByDescending(x => x.TotalSales)
            .Take(top)
            .ToListAsync();
    }

    public async Task<KpiDto> GetKpisAsync()
    {
        var sales = _context.FactInternetSales;

        var totalRevenue = await sales.SumAsync(s => s.SalesAmount);
        var totalOrders = await sales.Select(s => s.SalesOrderId).Distinct().CountAsync();
        var uniqueCustomers = await sales.Select(s => s.CustomerKey).Distinct().CountAsync();
        var totalCost = await sales.SumAsync(s => s.TotalProductCost);
        var grossProfitMargin = totalRevenue == 0 ? 0 : Math.Round((totalRevenue - totalCost) / totalRevenue * 100, 2);
        var avgOrderValue = totalOrders == 0 ? 0 : Math.Round(totalRevenue / totalOrders, 2);

        var bestSelling = await sales
            .Include(s => s.ProductKeyNavigation)
            .GroupBy(s => s.ProductKeyNavigation.ProductName)
            .OrderByDescending(g => g.Sum(x => x.SalesAmount))
            .Select(g => g.Key)
            .FirstOrDefaultAsync() ?? "N/A";

        return new KpiDto
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            UniqueCustomers = uniqueCustomers,
            GrossProfitMargin = grossProfitMargin,
            AvgOrderValue = avgOrderValue,
            BestSellingProduct = bestSelling
        };
    }
}
