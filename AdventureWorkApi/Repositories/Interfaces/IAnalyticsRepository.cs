using AdventureWorkApi.DTOs.Analytics;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface IAnalyticsRepository
{
    Task<IEnumerable<SalesByPeriodDto>> GetSalesByPeriodAsync(int year);
    Task<IEnumerable<SalesByProductDto>> GetSalesByProductAsync();
    Task<IEnumerable<SalesByCustomerDto>> GetTopCustomersAsync(int top = 20);
    Task<KpiDto> GetKpisAsync();
}
