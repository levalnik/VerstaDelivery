using Microsoft.EntityFrameworkCore;
using VerstaDeliveryService.Application.Abstractions.Repositories;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaDeliveryService.Infrastructure.DataAccess.Converters;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;
using VerstaDeliveryService.Infrastructure.DataAccess.Handlers;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Repositories;

public sealed class OrderRepository(
    IOrderHandler orderHandler,
    IOrderConverter orderConverter
    ) : IOrderRepository
{
    public async Task<OrderDto> AddAsync(OrderDto order, CancellationToken cancellationToken)
    {
        var result = await orderHandler.AddAsync(orderConverter.Convert(order),  cancellationToken);
        return orderConverter.Convert(result);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var entities = await orderHandler.GetAllAsync(cancellationToken);
        return entities.Select(orderConverter.Convert).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var entity = await orderHandler.GetByIdAsync(orderId, cancellationToken);
        return entity is null ? null : orderConverter.Convert(entity);
    }
}
