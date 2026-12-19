using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Guest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Phone { get; set; } = null!;

    [MaxLength(255)]
    public string? Email { get; set; }

    [Required]
    [MaxLength(50)]
    public string PassportNumber { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Reservation> Reservations { get; set; } = new();
}
