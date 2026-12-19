using System.Security.Claims;
using Application.Interfaces.Services;

namespace WebApi.Services;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public string UserName
    {
        get
        {
            var user = accessor.HttpContext?.User;
            return user?.Identity?.Name
                   ?? user?.FindFirst(ClaimTypes.Email)?.Value
                   ?? "system";
        }
    }
}
