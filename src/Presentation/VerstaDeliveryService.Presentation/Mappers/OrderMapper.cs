using Riok.Mapperly.Abstractions;
using VerstaDeliveryService.Application.Models.Dto;
using VerstaDeliveryService.Application.Models.Models;
using VerstaDeliveryService.Presentation.Models;

namespace VerstaDeliveryService.Presentation.Mappers;

[Mapper]
public sealed partial class OrderMapper
{
    public partial CreateOrderRequestDto Map(OrderCreateRequest request);
    public partial OrderResponse Map(DeliveryOrder order);
}
