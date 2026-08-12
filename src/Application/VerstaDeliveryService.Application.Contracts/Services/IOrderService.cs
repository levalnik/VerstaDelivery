using Microsoft.AspNetCore.Mvc;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaResult;

namespace VerstaDeliveryService.Application.Contracts.Services;

public interface IOrderService
{
    Task<Result<OrderDto>> CreateAsync(CreateOrderRequestDto requestDto, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken);
    Task<OrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken);
}