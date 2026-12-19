using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Room
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string RoomNumber { get; set; } = null!;

    public int RoomTypeId { get; set; }

    public RoomType RoomType { get; set; } = null!;

    public int Floor { get; set; }

    public bool IsActive { get; set; } = true;

    public bool NeedsCleaning { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Reservation> Reservations { get; set; } = new();
}
