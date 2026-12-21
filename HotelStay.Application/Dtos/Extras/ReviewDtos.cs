using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateReviewDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }
}

public class ReviewDto
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public string GuestName { get; set; } = null!;
    public string RoomNumber { get; set; } = null!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RoomRatingDto
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
}

public class ReviewSummaryDto
{
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public List<RoomRatingDto> Rooms { get; set; } = new();
    public List<ReviewDto> Latest { get; set; } = new();
}
