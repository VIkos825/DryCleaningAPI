using DryCleaningApi.Data;
using DryCleaningApi.Models;

namespace DryCleaningAPI.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IRepository<Client>? _clients;
    private IRepository<Service>? _services;
    private IRepository<Order>? _orders;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<Client> Clients => _clients ??= new Repository<Client>(_context);
    public IRepository<Service> Services => _services ??= new Repository<Service>(_context);
    public IRepository<Order> Orders => _orders ??= new Repository<Order>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}