namespace VerstaDeliveryService.Application.Models.Dto;

public sealed class OrderDto
{
    public Guid OrderId { get; init; }
    public string SenderCity { get; init; } = null!;
    public string SenderAddress { get; init; } = null!;
    public string RecipientCity { get; init; } = null!;
    public string RecipientAddress { get; init; } = null!;
    public decimal Weight { get; init; }
    public DateOnly PickupDate { get; init; }
    public DateTime CreatedAt { get; init; }
}
