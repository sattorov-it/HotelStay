using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateRoomDto
{
    [Required]
    [MaxLength(10)]
    public string RoomNumber { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    [Range(-5, 200)]
    public int Floor { get; set; }
}
