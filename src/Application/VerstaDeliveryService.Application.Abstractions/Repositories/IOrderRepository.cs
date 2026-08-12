using VerstaDeliveryService.Application.Models.Models;

namespace VerstaDeliveryService.Application.Abstractions.Repositories;

public interface IOrderRepository
{
    Task<DeliveryOrder> AddAsync(DeliveryOrder order, CancellationToken cancellationToken);
    Task<IReadOnlyList<DeliveryOrder>> GetAllAsync(CancellationToken cancellationToken);
    Task<DeliveryOrder?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken);
}
