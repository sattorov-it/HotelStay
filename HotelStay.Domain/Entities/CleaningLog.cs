using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Журнал уборки: кто и когда убрал номер.</summary>
public class CleaningLog
{
    [Key]
    public int Id { get; set; }

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string CleanedBy { get; set; } = null!;

    public DateTime CleanedAt { get; set; } = DateTime.UtcNow;
}
