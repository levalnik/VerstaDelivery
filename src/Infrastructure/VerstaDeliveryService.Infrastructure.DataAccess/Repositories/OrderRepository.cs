using Microsoft.EntityFrameworkCore;
using VerstaDeliveryService.Application.Abstractions.Repositories;
using VerstaDeliveryService.Application.Models.Models;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Repositories;

public sealed class OrderRepository(OrderDbContext context) : IOrderRepository
{
    public async Task<DeliveryOrder> AddAsync(DeliveryOrder order, CancellationToken cancellationToken)
    {
        var entity = new OrderDbo
        {
            OrderId = order.OrderId,
            SenderCity = order.SenderCity,
            SenderAddress = order.SenderAddress,
            RecipientCity = order.RecipientCity,
            RecipientAddress = order.RecipientAddress,
            Weight = order.Weight,
            PickupDate = order.PickupDate,
            CreatedAt = order.CreatedAt
        };

        await context.Orders.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public async Task<IReadOnlyList<DeliveryOrder>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entities = await context.Orders.OrderByDescending(order => order.CreatedAt).ToListAsync(cancellationToken);
        return entities.Select(Map).ToList();
    }

    public async Task<DeliveryOrder?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var entity = await context.Orders.SingleOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
        return entity is null ? null : Map(entity);
    }

    private static DeliveryOrder Map(OrderDbo dbo)
    {
        return new DeliveryOrder
        {
            OrderId = dbo.OrderId,
            SenderCity = dbo.SenderCity,
            SenderAddress = dbo.SenderAddress,
            RecipientCity = dbo.RecipientCity,
            RecipientAddress = dbo.RecipientAddress,
            Weight = dbo.Weight,
            PickupDate = dbo.PickupDate,
            CreatedAt = dbo.CreatedAt
        };
    }
}
