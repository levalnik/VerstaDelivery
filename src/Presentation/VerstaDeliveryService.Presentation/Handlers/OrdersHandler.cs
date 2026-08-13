using Microsoft.AspNetCore.Mvc;
using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Models.Exceptions;
using VerstaDeliveryService.Presentation.Mappers;
using VerstaDeliveryService.Presentation.Models;

namespace VerstaDeliveryService.Presentation.Handlers;

public sealed class OrdersHandler(
    IOrderService orderService,
    OrderMapper mapper
) : ControllerBase, IOrdersHandler
{
    public async Task<IActionResult> CreateOrder(OrderCreateRequest request, CancellationToken cancellationToken)
    {
        var result = await orderService.CreateAsync(mapper.Map(request), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new
            {
                error = result.GetError()
            });
        }

        return Ok(mapper.Map(result.GetValue()));
    }

    public async Task<IReadOnlyCollection<OrderResponse>> GetOrders(
        CancellationToken cancellationToken)
    {
        var orders = await orderService.GetOrdersAsync(cancellationToken);
        return orders.Select(mapper.Map).ToArray();
    }

    public async Task<OrderResponse> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderService.GetOrderAsync(orderId, cancellationToken);
        return order is null ? throw new OrderNotFoundException(orderId) : mapper.Map(order);
    }
}