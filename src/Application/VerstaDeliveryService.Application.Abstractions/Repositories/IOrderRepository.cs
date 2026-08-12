using VerstaDeliveryService.Application.Models.Dto;

namespace VerstaDeliveryService.Application.Abstractions.Repositories;

public interface IOrderRepository
{
    Task<OrderDto> AddAsync(OrderDto order, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderDto?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken);
}
