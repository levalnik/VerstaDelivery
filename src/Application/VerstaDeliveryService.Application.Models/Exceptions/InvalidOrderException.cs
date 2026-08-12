namespace VerstaDeliveryService.Application.Models.Exceptions;

public sealed class InvalidOrderException(string message) : Exception(message);