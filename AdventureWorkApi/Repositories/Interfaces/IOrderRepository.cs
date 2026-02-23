using AdventureWorkApi.Models.Oltp;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<(IEnumerable<SalesOrderHeader> Items, int TotalCount)> GetAllAsync(int page, int pageSize);
    Task<IEnumerable<SalesOrderHeader>> GetByCustomerPersonIdAsync(int personId);
    Task<SalesOrderHeader?> GetByIdAsync(int id);
    Task<SalesOrderHeader> CreateAsync(SalesOrderHeader order);
    Task<SpecialOfferProduct?> GetSpecialOfferForProductAsync(int productId);
}
