using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class StatusHistory
{
    [Key]
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string ChangedBy { get; set; } = null!;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
