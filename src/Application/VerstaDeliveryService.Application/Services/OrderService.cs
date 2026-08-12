using VerstaDeliveryService.Application.Abstractions.Repositories;
using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaOrderConverter.Converters;
using VerstaResult;

namespace VerstaDeliveryService.Application.Services;

public sealed class OrderService(
    IOrderRepository repository,
    IOrderConverter orderConverter
) : IOrderService
{
    public async Task<Result<DeliveryOrder>> CreateAsync(CreateOrderRequestDto requestDto, CancellationToken cancellationToken)
    {
        var validationResult = ValidateCreateRequest(requestDto);
        if (validationResult.IsFailure)
        {
            return Result<DeliveryOrder>.CreateFailure(validationResult.WithError());
        }
        
        var result = await repository.AddAsync(orderConverter.Convert(requestDto), cancellationToken);
        return Result<DeliveryOrder>.Success(result);
    }

    public Task<IReadOnlyList<DeliveryOrder>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<DeliveryOrder?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return repository.GetByIdAsync(orderId, cancellationToken);
    }
    
    private static Result<bool> ValidateCreateRequest(CreateOrderRequestDto requestDto)
    {
        if (string.IsNullOrWhiteSpace(requestDto.SenderCity))
            return Result<bool>.CreateFailure("Город отправителя обязателен.");

        if (string.IsNullOrWhiteSpace(requestDto.SenderAddress))
            return Result<bool>.CreateFailure("Адрес отправителя обязателен.");

        if (string.IsNullOrWhiteSpace(requestDto.RecipientCity))
            return Result<bool>.CreateFailure("Город получателя обязателен.");

        if (string.IsNullOrWhiteSpace(requestDto.RecipientAddress))
            return Result<bool>.CreateFailure("Адрес получателя обязателен.");

        if (requestDto.Weight <= 0)
            return Result<bool>.CreateFailure("Вес должен быть больше нуля.");

        if (requestDto.PickupDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return Result<bool>.CreateFailure("Дата получения не может быть в прошлом.");

        return Result<bool>.Success(true);
    }
}
