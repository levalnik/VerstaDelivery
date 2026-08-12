using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Converters;

public class OrderConverter : IOrderConverter
{
    public OrderDbo Convert(OrderDto orderDto) => new()
    {
        OrderId = orderDto.OrderId,
        SenderCity = orderDto.SenderCity,
        SenderAddress = orderDto.SenderAddress,
        RecipientCity = orderDto.RecipientCity,
        RecipientAddress = orderDto.RecipientAddress,
        Weight = orderDto.Weight,
        PickupDate = orderDto.PickupDate,
        CreatedAt = orderDto.CreatedAt
    };

    public OrderDto Convert(OrderDbo orderDbo) => new()
    {
        OrderId = orderDbo.OrderId,
        SenderCity = orderDbo.SenderCity,
        SenderAddress = orderDbo.SenderAddress,
        RecipientCity = orderDbo.RecipientCity,
        RecipientAddress = orderDbo.RecipientAddress,
        Weight = orderDbo.Weight,
        PickupDate = orderDbo.PickupDate,
        CreatedAt = orderDbo.CreatedAt
    };
}