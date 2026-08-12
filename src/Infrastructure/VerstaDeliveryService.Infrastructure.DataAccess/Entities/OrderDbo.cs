using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VerstaDeliveryService.Infrastructure.DataAccess.Entities;

[Table("Orders")]
public sealed class OrderDbo
{
    [Key]
    public Guid OrderId { get; set; }
    [Required]
    public string SenderCity { get; set; } = null!;
    [Required]
    public string SenderAddress { get; set; } = null!;
    [Required]
    public string RecipientCity { get; set; } = null!;
    [Required]
    public string RecipientAddress { get; set; } = null!;
    [Required]
    public decimal Weight { get; set; }
    [Required]
    public DateOnly PickupDate { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
}
