using DryCleaningApi.Models;

namespace DryCleaningAPI.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<Client> Clients { get; }
    IRepository<Service> Services { get; }
    IRepository<Order> Orders { get; }
    Task<int> SaveChangesAsync();
}