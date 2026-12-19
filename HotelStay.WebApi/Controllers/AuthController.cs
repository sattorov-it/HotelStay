using System.Net;
using Application.Dtos;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Constants;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>Вход, выход, регистрация сотрудников и роли.</summary>
[ApiController]
[Produces("application/json")]
[Route("api/auth")]
[ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    RoleManager<IdentityRole> roleManager,
    IJwtTokenService tokenService,
    IEmailSender emailSender,
    ILogger<AuthController> logger) : ControllerBase
{
    private IActionResult ToResult<T>(ApiResponse<T> response) => StatusCode((int)response.StatusCode, response);

    private static string Errors(IdentityResult result) => string.Join("; ", result.Errors.Select(e => e.Description));

    /// <summary>Регистрация доступна всем. Новый пользователь получает роль Housekeeper, повысить роль может только Admin (assign-role).</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        var user = new AppUser { UserName = request.Email, Email = request.Email, FullName = request.FullName };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(result)));

        await userManager.AddToRoleAsync(user, Roles.Housekeeper);
        return ToResult(new ApiResponse<string>(HttpStatusCode.OK, "Registered with the Housekeeper role.", user.Id));
    }

    /// <summary>Вход. Возвращает JWT-токен и срок его действия.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Unauthorized, "Invalid email or password."));

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);
        if (result.IsLockedOut)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Locked, "Account is locked. Try again later."));
        if (!result.Succeeded)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Unauthorized, "Invalid email or password."));

        var token = await tokenService.GenerateToken(user.Id);
        return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.OK, "Login successful.", token));
    }

    /// <summary>Выход. Клиент удаляет токен.</summary>
    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
    public IActionResult Logout() =>
        ToResult(new ApiResponse<string>(HttpStatusCode.OK, "You have been logged out. Delete the token on the client."));

    /// <summary>Письмо с токеном сброса пароля. Ответ одинаков, есть такой email или нет.</summary>
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            try
            {
                await emailSender.SendEmailAsync(request.Email, "Password reset",
                    $"<p>UserId: {WebUtility.HtmlEncode(user.Id)}</p><p>Token: {WebUtility.HtmlEncode(token)}</p>");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send the password reset e-mail.");
            }
        }

        return ToResult(new ApiResponse<string>(HttpStatusCode.OK, "If such an email exists, a message has been sent."));
    }

    /// <summary>Новый пароль по токену из письма.</summary>
    [AllowAnonymous]
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "Invalid request."));

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        return result.Succeeded
            ? ToResult(new ApiResponse<string>(HttpStatusCode.OK, "Password has been changed."))
            : ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(result)));
    }

    /// <summary>Назначение роли (Admin, Manager, Housekeeper). Заменяет прежнюю роль пользователя.</summary>
    [Authorize(Roles = Roles.AdminOnly)]
    [HttpPost("assign-role")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto request)
    {
        var role = Roles.All.FirstOrDefault(r => r.Equals(request.Role?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (role is null || !await roleManager.RoleExistsAsync(role))
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest,
                $"Unknown role. Allowed: {string.Join(", ", Roles.All)}."));

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.NotFound, "User not found."));

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removed = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removed.Succeeded)
                return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(removed)));
        }

        var added = await userManager.AddToRoleAsync(user, role);
        return added.Succeeded
            ? ToResult(new ApiResponse<string>(HttpStatusCode.OK, $"Role {role} assigned."))
            : ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(added)));
    }
}