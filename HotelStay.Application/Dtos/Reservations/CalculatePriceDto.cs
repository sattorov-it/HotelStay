using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CalculatePriceDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    public DateTime CheckInDate { get; set; }

    [Required]
    public DateTime CheckOutDate { get; set; }
}
