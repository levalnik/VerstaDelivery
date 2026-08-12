using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Infrastructure.DataAccess.Entities;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Converters;

public interface IOrderConverter
{
    OrderDbo Convert(OrderDto orderDto);
    OrderDto Convert(OrderDbo orderDbo);
}