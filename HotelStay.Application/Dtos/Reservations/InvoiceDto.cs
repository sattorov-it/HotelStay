namespace Application.Dtos;

public class InvoiceDto
{
    public int ReservationId { get; set; }
    public string GuestName { get; set; } = null!;
    public string RoomNumber { get; set; } = null!;
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int Nights { get; set; }
    public decimal NightPrice { get; set; }
    public decimal RoomsAmount { get; set; }
    public List<InvoiceLineDto> Lines { get; set; } = new();
    public decimal ServicesAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Debt { get; set; }
}
