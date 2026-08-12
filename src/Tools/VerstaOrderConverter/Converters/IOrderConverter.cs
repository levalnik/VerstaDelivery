using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;

namespace VerstaOrderConverter.Converters;

public interface IOrderConverter
{
    DeliveryOrder Convert(CreateOrderRequestDto requestDto);
}