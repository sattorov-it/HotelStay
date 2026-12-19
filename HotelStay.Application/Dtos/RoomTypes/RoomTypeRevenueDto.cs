namespace Application.Dtos;

public class RoomTypeRevenueDto
{
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = null!;
    public int ReservationsCount { get; set; }
    public int Nights { get; set; }
    public decimal RoomsRevenue { get; set; }
}
