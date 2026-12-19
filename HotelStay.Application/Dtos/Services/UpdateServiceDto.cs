using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class UpdateServiceDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Range(0.01, 99999999)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; }
}
