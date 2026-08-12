using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Handlers;

public interface IOrderHandler
{
    Task<OrderDbo> AddAsync(OrderDbo order, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDbo>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderDbo?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken);

}