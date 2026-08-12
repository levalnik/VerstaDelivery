using Microsoft.AspNetCore.Mvc;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaResult;

namespace VerstaDeliveryService.Application.Contracts.Services;

public interface IOrderService
{
    Task<Result<DeliveryOrder>> CreateAsync(CreateOrderRequestDto requestDto, CancellationToken cancellationToken);
    Task<IReadOnlyList<DeliveryOrder>> GetOrdersAsync(CancellationToken cancellationToken);
    Task<DeliveryOrder?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken);
}