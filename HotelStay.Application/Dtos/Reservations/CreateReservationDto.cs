using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateReservationDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Range(1, int.MaxValue)]
    public int GuestId { get; set; }

    [Required]
    public DateTime CheckInDate { get; set; }

    [Required]
    public DateTime CheckOutDate { get; set; }

    [Range(1, 100)]
    public int GuestsCount { get; set; }
}
