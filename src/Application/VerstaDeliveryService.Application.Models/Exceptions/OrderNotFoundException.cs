namespace VerstaDeliveryService.Application.Models.Exceptions;

public sealed class OrderNotFoundException(Guid orderId) : Exception($"Заказ с идентификатором {orderId} не найден.");