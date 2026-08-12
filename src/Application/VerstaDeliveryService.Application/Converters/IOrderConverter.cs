using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;

namespace VerstaDeliveryService.Application.Converters;

public interface IOrderConverter
{
    DeliveryOrder Convert(CreateOrderRequestDto requestDto);
    OrderDto Convert(DeliveryOrder order);
}