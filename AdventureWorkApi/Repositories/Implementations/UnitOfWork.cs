using AdventureWorkApi.Data;
using AdventureWorkApi.Repositories.Interfaces;

namespace AdventureWorkApi.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly OltpDbContext _context;

    private IAuthRepository? _auth;
    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private IOrderRepository? _orders;
    private ICustomerRepository? _customers;

    public UnitOfWork(OltpDbContext context)
    {
        _context = context;
    }

    public IAuthRepository Auth => _auth ??= new AuthRepository(_context);
    public IProductRepository Products => _products ??= new ProductRepository(_context);
    public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
    public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
