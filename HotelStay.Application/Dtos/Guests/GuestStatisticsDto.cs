namespace Application.Dtos;

public class GuestStatisticsDto
{
    public int GuestId { get; set; }
    public string FullName { get; set; } = null!;
    public int StaysCount { get; set; }
    public int TotalNights { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? LastCheckOutDate { get; set; }
}
