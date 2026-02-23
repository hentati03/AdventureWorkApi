using AdventureWorkApi.Data;
using AdventureWorkApi.Models.Oltp;
using AdventureWorkApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorkApi.Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly OltpDbContext _context;

    public OrderRepository(OltpDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<SalesOrderHeader> Items, int TotalCount)> GetAllAsync(int page, int pageSize)
    {
        var query = _context.SalesOrderHeaders
            .Include(o => o.SalesOrderDetails)
            .Include(o => o.Customer)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<SalesOrderHeader>> GetByCustomerPersonIdAsync(int personId)
    {
        return await _context.SalesOrderHeaders
            .Include(o => o.SalesOrderDetails)
            .Include(o => o.Customer)
            .Where(o => o.Customer.PersonId == personId)
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<SalesOrderHeader?> GetByIdAsync(int id)
    {
        return await _context.SalesOrderHeaders
            .Include(o => o.SalesOrderDetails)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.SalesOrderId == id);
    }

    public async Task<SalesOrderHeader> CreateAsync(SalesOrderHeader order)
    {
        _context.SalesOrderHeaders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<SpecialOfferProduct?> GetSpecialOfferForProductAsync(int productId)
    {
        // Prefer SpecialOfferId = 1 (No Discount) if it exists for this product,
        // otherwise take the first available offer for this product
        return await _context.SpecialOfferProducts
            .Where(s => s.ProductId == productId)
            .OrderBy(s => s.SpecialOfferId)
            .FirstOrDefaultAsync();
    }
}
