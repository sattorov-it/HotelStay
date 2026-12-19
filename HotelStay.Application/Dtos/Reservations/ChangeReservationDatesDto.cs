using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class ChangeReservationDatesDto
{
    [Required]
    public DateTime CheckInDate { get; set; }

    [Required]
    public DateTime CheckOutDate { get; set; }
}
