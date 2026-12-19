namespace Application.Dtos;

public class PriceCalculationDto
{
    public int RoomId { get; set; }
    public int Nights { get; set; }
    public decimal NightPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsAvailable { get; set; }
}
