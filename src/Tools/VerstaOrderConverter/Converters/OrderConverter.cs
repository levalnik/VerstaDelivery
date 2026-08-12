using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;

namespace VerstaOrderConverter.Converters;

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
}