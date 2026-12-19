using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Reservation
{
    [Key]
    public int Id { get; set; }

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public int GuestId { get; set; }

    public Guest Guest { get; set; } = null!;

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public int GuestsCount { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;

    public decimal NightPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<ReservationService> Services { get; set; } = new();

    public List<Payment> Payments { get; set; } = new();

    public List<StatusHistory> History { get; set; } = new();
}
