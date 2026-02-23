using AdventureWorkApi.Data;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class CustomerRepository : ICustomerRepository
{
    private readonly OltpDbContext _context;

    public CustomerRepository(OltpDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Customer> Items, int TotalCount)> GetAllAsync(int page, int pageSize, string search = "")
    {
        var query = _context.Customers
            .Include(c => c.Person)
                .ThenInclude(p => p!.EmailAddresses)
            .Include(c => c.Store)
            .Where(c => c.Person != null
                && c.Person.EmailAddresses.Any(e => e.EmailAddress1 != null))
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.AccountNumber.ToLower().Contains(term) ||
                c.Person!.FirstName.ToLower().Contains(term) ||
                c.Person.LastName.ToLower().Contains(term) ||
                c.Person.EmailAddresses.Any(e => e.EmailAddress1 != null && e.EmailAddress1.ToLower().Contains(term))
            );
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.CustomerId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Person)
                .ThenInclude(p => p!.EmailAddresses)
            .Include(c => c.Store)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerId == id);
    }

    public async Task<Customer?> GetByPersonIdAsync(int personId)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.PersonId == personId);
    }
}
