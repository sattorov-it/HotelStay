using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Data;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
}
