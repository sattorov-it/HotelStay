using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Уведомление гостю на сайте (подтверждение брони, напоминание о заезде и т.д.).</summary>
public class Notification
{
    [Key]
    public int Id { get; set; }

    public int GuestId { get; set; }

    public Guest Guest { get; set; } = null!;

    /// <summary>Код: ReservationCreated, Confirmed, CheckedIn, CheckedOut, Cancelled, NoShow, PaymentAccepted, RoomChanged, CheckInReminder.</summary>
    [Required]
    [MaxLength(30)]
    public string Type { get; set; } = null!;

    public int? ReservationId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
