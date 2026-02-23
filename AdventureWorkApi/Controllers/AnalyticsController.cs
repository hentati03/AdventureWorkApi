using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorkApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsRepository _analyticsRepo;

    public AnalyticsController(IAnalyticsRepository analyticsRepo)
    {
        _analyticsRepo = analyticsRepo;
    }

    /// <summary>
    /// Total sales grouped by month for a given year
    /// </summary>
    [HttpGet("sales/period")]
    public async Task<IActionResult> GetSalesByPeriod([FromQuery] int year = 2013)
    {
        var result = await _analyticsRepo.GetSalesByPeriodAsync(year);
        return Ok(result);
    }

    /// <summary>
    /// Total sales revenue grouped by product category
    /// </summary>
    [HttpGet("sales/product")]
    public async Task<IActionResult> GetSalesByProduct()
    {
        var result = await _analyticsRepo.GetSalesByProductAsync();
        return Ok(result);
    }

    /// <summary>
    /// Top 20 customers by total sales
    /// </summary>
    [HttpGet("sales/customer")]
    public async Task<IActionResult> GetSalesByCustomer()
    {
        var result = await _analyticsRepo.GetTopCustomersAsync();
        return Ok(result);
    }

    /// <summary>
    /// Key performance indicators: revenue, orders, customers, profit margin, avg order, best seller
    /// </summary>
    [HttpGet("kpis")]
    public async Task<IActionResult> GetKpis()
    {
        var result = await _analyticsRepo.GetKpisAsync();
        return Ok(result);
    }
}
