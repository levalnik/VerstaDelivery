namespace VerstaDeliveryService.Application.Models.Exceptions;

public sealed class OrdersNotFoundException() : Exception("No orders were found.");