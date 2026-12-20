using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

/// <summary>Бронь, которую гость создаёт сам (гость определяется по токену).</summary>
public class GuestBookingDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    public DateTime CheckInDate { get; set; }

    [Required]
    public DateTime CheckOutDate { get; set; }

    [Range(1, 100)]
    public int GuestsCount { get; set; }
}
