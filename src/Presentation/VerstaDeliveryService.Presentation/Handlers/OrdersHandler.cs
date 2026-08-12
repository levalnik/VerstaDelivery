using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Models.Exceptions;
using VerstaDeliveryService.Presentation.Mappers;
using VerstaDeliveryService.Presentation.Models;

namespace VerstaDeliveryService.Presentation.Handlers;

public sealed class OrdersHandler(
    IOrderService orderService,
    OrderMapper mapper
) : IOrdersHandler
{
    public async Task<OrderResponse> CreateOrder(OrderCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(mapper.Map(request), cancellationToken);
        if (result.IsFailure)
        {
            throw new InvalidOrderException(result.WithError());
        }
        return mapper.Map(result.WithValue());
    }

    public async Task<IReadOnlyCollection<OrderResponse>> GetOrders(CancellationToken cancellationToken)
    {
        var orders = await orderService.GetOrdersAsync(cancellationToken);
        return orders.Count == 0 ? throw new OrdersNotFoundException() : orders.Select(mapper.Map).ToArray();
    }

    public async Task<OrderResponse> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderService.GetOrderAsync(orderId, cancellationToken);
        return order is null ? throw new OrderNotFoundException(orderId) : mapper.Map(order);
    }
}