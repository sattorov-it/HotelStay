using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

/// <summary>Журнал действий сотрудников: кто, что и когда сделал.</summary>
public class AuditLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(256)]
    public string UserName { get; set; } = null!;

    /// <summary>Код действия, например ReservationStatus или PaymentAdded.</summary>
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = null!;

    /// <summary>Номер брони, номера, услуги и т.д.</summary>
    public int? ObjectId { get; set; }

    [MaxLength(255)]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
