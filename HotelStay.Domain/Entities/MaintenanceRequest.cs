using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Заявка на обслуживание номера (сломан кран, не работает кондиционер).</summary>
public class MaintenanceRequest
{
    [Key]
    public int Id { get; set; }

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = null!;

    /// <summary>New, InProgress или Done.</summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "New";

    [Required]
    [MaxLength(256)]
    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
