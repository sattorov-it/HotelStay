using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class ChangeReservationRoomDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }
}
