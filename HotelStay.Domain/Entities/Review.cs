using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Отзыв гостя после выезда. На одну бронь один отзыв.</summary>
public class Review
{
    [Key]
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public int GuestId { get; set; }

    public Guest Guest { get; set; } = null!;

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    /// <summary>Оценка от 1 до 5.</summary>
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
