using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateRoomBlockDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    [MaxLength(255)]
    public string Reason { get; set; } = null!;
}

public class RoomBlockDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = null!;
    public string CreatedBy { get; set; } = null!;
}
