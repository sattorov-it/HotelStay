namespace Application.Dtos;

public class OccupancyDto
{
    public DateTime Date { get; set; }
    public int TotalRooms { get; set; }
    public int OccupiedRooms { get; set; }
    public decimal OccupancyPercent { get; set; }
}
