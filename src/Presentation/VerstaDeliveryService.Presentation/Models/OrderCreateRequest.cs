using System.ComponentModel.DataAnnotations;

namespace VerstaDeliveryService.Presentation.Models;

public sealed class OrderCreateRequest
{
    [Required]
    public string SenderCity { get; set; } = null!;

    [Required]
    public string SenderAddress { get; set; } = null!;

    [Required]
    public string RecipientCity { get; set; } = null!;

    [Required]
    public string RecipientAddress { get; set; } = null!;

    [Required]
    [Range(0.1, 10000)]
    public decimal Weight { get; set; }

    [Required]
    public DateOnly PickupDate { get; set; }
}
