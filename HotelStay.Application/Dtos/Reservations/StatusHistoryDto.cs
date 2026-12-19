namespace Application.Dtos;

public class StatusHistoryDto
{
    public string Status { get; set; } = null!;
    public string ChangedBy { get; set; } = null!;
    public DateTime ChangedAt { get; set; }
}
