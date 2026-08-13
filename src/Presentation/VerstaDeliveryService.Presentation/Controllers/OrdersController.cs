using Microsoft.AspNetCore.Mvc;
using VerstaDeliveryService.Presentation.Handlers;
using VerstaDeliveryService.Presentation.Models;

namespace VerstaDeliveryService.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(
    IOrdersHandler ordersHandler
) : ControllerBase
{
    [HttpPost]
    public Task<IActionResult> CreateOrder([FromBody] OrderCreateRequest request, CancellationToken cancellationToken)
        => ordersHandler.CreateOrder(request, cancellationToken);

    [HttpGet]
    public Task<IReadOnlyCollection<OrderResponse>> GetOrders(CancellationToken cancellationToken)
        => ordersHandler.GetOrders(cancellationToken);

    [HttpGet("{orderId:guid}")]
    public Task<OrderResponse> GetOrder(Guid orderId, CancellationToken cancellationToken)
        => ordersHandler.GetOrder(orderId, cancellationToken);
}