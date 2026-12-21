using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateMaintenanceDto
{
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = null!;
}

public class UpdateMaintenanceStatusDto
{
    /// <summary>New, InProgress или Done.</summary>
    [Required]
    public string Status { get; set; } = null!;
}

public class MaintenanceDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
