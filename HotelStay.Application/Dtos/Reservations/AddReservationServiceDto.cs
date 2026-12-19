using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class AddReservationServiceDto
{
    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}
