using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class UpdateRoomTypeDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [Range(0.01, 99999999)]
    public decimal BasePrice { get; set; }

    [Range(1, 100)]
    public int Capacity { get; set; }
}
