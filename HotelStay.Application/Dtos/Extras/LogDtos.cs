namespace Application.Dtos;

public class CleaningLogDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = null!;
    public string CleanedBy { get; set; } = null!;
    public DateTime CleanedAt { get; set; }
}

public class AuditLogDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = null!;
    public string Action { get; set; } = null!;
    public int? ObjectId { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationDto
{
    public int Id { get; set; }
    public string Type { get; set; } = null!;
    public int? ReservationId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Тип номера для публичного каталога (без входа).</summary>
public class PublicRoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public int Capacity { get; set; }
    public int RoomsCount { get; set; }
}
