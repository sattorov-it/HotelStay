namespace Application.Dtos;

public class RoomDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = null!;
    public int Floor { get; set; }
    public decimal BasePrice { get; set; }
    public int Capacity { get; set; }
    public bool IsActive { get; set; }
    public bool NeedsCleaning { get; set; }
}
