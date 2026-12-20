using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

public class AssignRoleDto
{
    /// <summary>Телефон пользователя.</summary>
    [Required]
    public string Phone { get; set; } = null!;

    /// <summary>Admin, Manager или Housekeeper. Заменяет прежнюю роль пользователя.</summary>
    [Required]
    public string Role { get; set; } = null!;
}
