using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class RegisterDto
{
    [Required]
    [MaxLength(255)]
    public string FullName { get; set; } = null!;

    /// <summary>Телефон сотрудника, по нему он входит.</summary>
    [Required]
    public string Phone { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
