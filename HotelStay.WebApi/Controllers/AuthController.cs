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

/// <summary>Вход, выход, регистрация гостей и сотрудников, роли.</summary>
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

    // из телефона оставляем только цифры: +992 90 123-45-67 и 992901234567 это один номер
    private static string OnlyDigits(string? text) => new string((text ?? "").Where(char.IsDigit).ToArray());

    /// <summary>Регистрация гостя по телефону и паролю. Доступна всем, роль Guest.</summary>
    [AllowAnonymous]
    [HttpPost("register-guest")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterGuest([FromBody] RegisterGuestDto request)
    {
        var phone = OnlyDigits(request.Phone);
        if (phone.Length < 9 || phone.Length > 15)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "Phone number must contain from 9 to 15 digits."));

        if (await userManager.FindByNameAsync(phone) is not null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "This phone number is already registered."));

        var user = new AppUser { UserName = phone, PhoneNumber = phone, FullName = request.FullName.Trim() };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(result)));

        await userManager.AddToRoleAsync(user, Roles.Guest);
        return ToResult(new ApiResponse<string>(HttpStatusCode.OK, "Registered as a guest. Log in with your phone number.", user.Id));
    }

    /// <summary>Создание сотрудника по телефону (только Admin). Новый сотрудник получает роль Housekeeper, роль меняется через assign-role.</summary>
    [Authorize(Roles = Roles.AdminOnly)]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        var phone = OnlyDigits(request.Phone);
        if (phone.Length < 9 || phone.Length > 15)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "Phone number must contain from 9 to 15 digits."));

        if (await userManager.FindByNameAsync(phone) is not null)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, "This phone number is already registered."));

        var user = new AppUser { UserName = phone, PhoneNumber = phone, FullName = request.FullName };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return ToResult(new ApiResponse<string>(HttpStatusCode.BadRequest, Errors(result)));

        await userManager.AddToRoleAsync(user, Roles.Housekeeper);
        return ToResult(new ApiResponse<string>(HttpStatusCode.OK, "Registered with the Housekeeper role.", user.Id));
    }

    /// <summary>Вход по телефону и паролю (все роли). Возвращает JWT-токен и срок его действия.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var login = request.Login.Trim();
        var user = await userManager.FindByNameAsync(OnlyDigits(login));
        if (user is null)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Unauthorized, "Invalid login or password."));

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);
        if (result.IsLockedOut)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Locked, "Account is locked. Try again later."));
        if (!result.Succeeded)
            return ToResult(new ApiResponse<LoginResponse>(HttpStatusCode.Unauthorized, "Invalid login or password."));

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

        var user = await userManager.FindByNameAsync(OnlyDigits(request.Phone));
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