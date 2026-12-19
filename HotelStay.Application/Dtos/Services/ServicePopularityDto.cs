namespace Application.Dtos;

public class ServicePopularityDto
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = null!;
    public int TotalQuantity { get; set; }
    public int ReservationsCount { get; set; }
    public decimal Revenue { get; set; }
}
