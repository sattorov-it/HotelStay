using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class UpdateRoomDto
{
    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    [Range(-5, 200)]
    public int Floor { get; set; }

    public bool IsActive { get; set; }
}
