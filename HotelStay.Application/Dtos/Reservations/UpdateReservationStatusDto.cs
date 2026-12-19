using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class UpdateReservationStatusDto
{
    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;
}
