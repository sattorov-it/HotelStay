namespace Application.Dtos;

public class DebtorDto
{
    public int ReservationId { get; set; }
    public string GuestName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string RoomNumber { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Debt { get; set; }
}
