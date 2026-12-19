using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class CreateGuestDto
{
    [Required]
    [MaxLength(255)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Phone { get; set; } = null!;

    [OptionalEmail]
    [MaxLength(255)]
    public string? Email { get; set; }

    [Required]
    [MaxLength(50)]
    public string PassportNumber { get; set; } = null!;
}
