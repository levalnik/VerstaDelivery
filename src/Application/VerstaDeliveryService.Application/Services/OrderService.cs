using VerstaDeliveryService.Application.Abstractions.Repositories;
using VerstaDeliveryService.Application.Contracts.Services;
using VerstaDeliveryService.Application.Converters;
using VerstaDeliveryService.Application.Models.Dictionaries;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaResult;
using VerstaResult.Results;

namespace VerstaDeliveryService.Application.Services;

public sealed class OrderService(
    IOrderRepository repository,
    IOrderConverter orderConverter
) : IOrderService
{
    public async Task<Result<OrderDto>> CreateAsync(CreateOrderRequestDto requestDto,
        CancellationToken cancellationToken)
    {
        var order = orderConverter.Convert(requestDto);
        var validationResult = Validate(order);
        if (validationResult.IsFailure)
        {
            return Result<OrderDto>.CreateFailure(validationResult.GetError());
        }

        var result = await repository.AddAsync(orderConverter.Convert(order), cancellationToken);
        return Result<OrderDto>.Success(result);
    }

    public Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken)
        => repository.GetAllAsync(cancellationToken);

    public Task<OrderDto?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken)
        => repository.GetByIdAsync(orderId, cancellationToken);

    private Result<bool> Validate(DeliveryOrder order)
    {
        if (string.IsNullOrWhiteSpace(order.SenderCity))
            return Result<bool>.CreateFailure("Город отправителя обязателен.");

        if (!CityDictionary.Cities.Contains(order.SenderCity, StringComparer.OrdinalIgnoreCase))
            return Result<bool>.CreateFailure($"Город отправителя '{order.SenderCity}' не найден.");

        if (string.IsNullOrWhiteSpace(order.SenderAddress))
            return Result<bool>.CreateFailure("Адрес отправителя обязателен.");

        if (string.IsNullOrWhiteSpace(order.RecipientCity))
            return Result<bool>.CreateFailure("Город получателя обязателен.");

        if (!CityDictionary.Cities.Contains(order.RecipientCity, StringComparer.OrdinalIgnoreCase))
            return Result<bool>.CreateFailure($"Город получателя '{order.RecipientCity}' не найден.");

        if (string.IsNullOrWhiteSpace(order.RecipientAddress))
            return Result<bool>.CreateFailure("Адрес получателя обязателен.");

        if (order.Weight <= 0)
            return Result<bool>.CreateFailure("Вес должен быть больше нуля.");

        if (order.PickupDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return Result<bool>.CreateFailure("Дата забора не может быть в прошлом.");

        return Result<bool>.Success(true);
    }
}