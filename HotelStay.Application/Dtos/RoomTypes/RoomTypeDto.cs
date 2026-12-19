namespace Application.Dtos;

public class RoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public int Capacity { get; set; }
}
