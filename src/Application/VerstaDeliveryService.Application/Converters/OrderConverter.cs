using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;

namespace VerstaDeliveryService.Application.Converters;

public class OrderConverter : IOrderConverter
{
    public DeliveryOrder Convert(CreateOrderRequestDto requestDto) => new()
    {
        OrderId = Guid.NewGuid(),
        SenderCity = requestDto.SenderCity,
        SenderAddress = requestDto.SenderAddress,
        RecipientCity = requestDto.RecipientCity,
        RecipientAddress = requestDto.RecipientAddress,
        Weight = requestDto.Weight,
        PickupDate = requestDto.PickupDate,
        CreatedAt = DateTime.UtcNow
    };

    public OrderDto Convert(DeliveryOrder order) => new()
    {
        OrderId = order.OrderId,
        SenderCity = order.SenderCity,
        SenderAddress = order.SenderAddress,
        RecipientCity = order.RecipientCity,
        RecipientAddress = order.RecipientAddress,
        Weight = order.Weight,
        PickupDate = order.PickupDate,
        CreatedAt = order.CreatedAt
    };
}