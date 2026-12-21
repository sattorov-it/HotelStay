using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Блокировка номера на даты (ремонт, закрытие). Обе даты входят в период.</summary>
public class RoomBlock
{
    [Key]
    public int Id { get; set; }

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Required]
    [MaxLength(255)]
    public string Reason { get; set; } = null!;

    [Required]
    [MaxLength(256)]
    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
