using Microsoft.AspNetCore.Mvc;
using VerstaDeliveryService.Presentation.Models;

namespace VerstaDeliveryService.Presentation.Handlers;

public interface IOrdersHandler
{
    Task<OrderResponse> CreateOrder(OrderCreateRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<OrderResponse>> GetOrders(CancellationToken cancellationToken);

    Task<OrderResponse> GetOrder(Guid orderId, CancellationToken cancellationToken);
}