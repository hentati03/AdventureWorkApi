using AdventureWorkApi.Models.Oltp;

namespace AdventureWorkApi.Repositories.Interfaces;

public interface ICustomerRepository
{
    Task<(IEnumerable<Customer> Items, int TotalCount)> GetAllAsync(int page, int pageSize, string search = "");
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer?> GetByPersonIdAsync(int personId);
}
