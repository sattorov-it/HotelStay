using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class AddPaymentDto
{
    [Range(0.01, 99999999)]
    public decimal Amount { get; set; }

    /// <summary>Cash или Card.</summary>
    [Required]
    [MaxLength(20)]
    public string Method { get; set; } = null!;
}
