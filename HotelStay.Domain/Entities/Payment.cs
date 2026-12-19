using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Payment
{
    [Key]
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public decimal Amount { get; set; }

    [Required]
    [MaxLength(20)]
    public string Method { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
