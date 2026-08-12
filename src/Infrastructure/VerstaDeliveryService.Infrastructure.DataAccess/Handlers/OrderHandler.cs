using Microsoft.EntityFrameworkCore;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Handlers;

public class OrderHandler(OrderDbContext context) : IOrderHandler
{
    public async Task<OrderDbo> AddAsync(OrderDbo order, CancellationToken cancellationToken)
    {
        var result = await context.Orders.AddAsync(order, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return result.Entity;
    }

    public async Task<IReadOnlyList<OrderDbo>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Orders.OrderByDescending(order => order.CreatedAt).ToListAsync(cancellationToken);
    

    public Task<OrderDbo?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken)
        => context.Orders.SingleOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);
}