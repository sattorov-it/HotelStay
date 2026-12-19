namespace Application.Dtos;

public class ReservationDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int GuestId { get; set; }
    public string GuestName { get; set; } = null!;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int GuestsCount { get; set; }
    public string Status { get; set; } = null!;
    public decimal NightPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public List<ReservationServiceDto> Services { get; set; } = new();
}
