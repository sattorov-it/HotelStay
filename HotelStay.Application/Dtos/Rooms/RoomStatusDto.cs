namespace Application.Dtos;

public class RoomStatusDto
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int Floor { get; set; }
    public string Status { get; set; } = null!;
    public int? ReservationId { get; set; }
    public string? GuestName { get; set; }
    public bool NeedsCleaning { get; set; }
}
