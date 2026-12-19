namespace Application.Dtos;

public class GuestDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public string PassportNumber { get; set; } = null!;
}
