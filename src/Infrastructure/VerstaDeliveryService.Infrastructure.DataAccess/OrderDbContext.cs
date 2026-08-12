using Microsoft.EntityFrameworkCore;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<OrderDbo> Orders => Set<OrderDbo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderDbo>().HasKey(order => order.OrderId);
        modelBuilder.Entity<OrderDbo>().Property(order => order.SenderCity).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.SenderAddress).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.RecipientCity).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.RecipientAddress).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.Weight).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.PickupDate).IsRequired();
        modelBuilder.Entity<OrderDbo>().Property(order => order.CreatedAt).IsRequired();
    }
}
