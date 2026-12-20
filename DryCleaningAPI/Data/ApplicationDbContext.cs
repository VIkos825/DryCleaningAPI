using DryCleaningApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DryCleaningApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Настройка связей (Fluent API)
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Client)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Service)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // 2. Заполнение тестовыми данными (Seed Data) - по 5 записей на сущность
        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, FullName = "Куприянова Виктория Владимировна", Phone = "+79876543210" },
            new Client { Id = 2, FullName = "Иванов Иван Иванович", Phone = "+79001112233" },
            new Client { Id = 3, FullName = "Сидоров Алексей Павлович", Phone = "+79007778899" },
            new Client { Id = 4, FullName = "Смирнова Ольга Викторовна", Phone = "+79001234567" },
            new Client { Id = 5, FullName = "Кузнецов Дмитрий Александрович", Phone = "+79009876543" }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Химчистка веще", BasePrice = 500 },
            new Service { Id = 2, Name = "Химчистка дивана", BasePrice = 2500 },
            new Service { Id = 3, Name = "Чистка ковров", BasePrice = 300 },
            new Service { Id = 4, Name = "Глажка рубашек", BasePrice = 200 },
            new Service { Id = 5, Name = "Стирка пуховика", BasePrice = 1200 }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, ClientId = 1, ServiceId = 1, OrderDate = new DateTime(2026, 12, 15), Status = "Готов", FinalPrice = 500 },
            new Order { Id = 2, ClientId = 2, ServiceId = 2, OrderDate = new DateTime(2026, 12, 16), Status = "В процессе", FinalPrice = 2500 },
            new Order { Id = 3, ClientId = 3, ServiceId = 4, OrderDate = new DateTime(2026, 12, 17), Status = "Принят", FinalPrice = 400 },
            new Order { Id = 4, ClientId = 4, ServiceId = 5, OrderDate = new DateTime(2026, 12, 18), Status = "Выдан", FinalPrice = 1200 },
            new Order { Id = 5, ClientId = 5, ServiceId = 3, OrderDate = new DateTime(2026, 12, 19), Status = "Принят", FinalPrice = 900 }
        );
    }
}