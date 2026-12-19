using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class AssignRoleDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    /// <summary>Admin, Manager или Housekeeper. Заменяет прежнюю роль пользователя.</summary>
    [Required]
    public string Role { get; set; } = null!;
}
