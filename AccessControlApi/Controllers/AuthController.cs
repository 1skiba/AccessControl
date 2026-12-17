using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AccessControlApi.DTOs;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessControlApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    [EndpointSummary("Logowanie administratora")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        if (response is null)
        {
            return Unauthorized(new { message = "Nieprawidłowa nazwa użytkownika lub hasło." });
        }

        return Ok(response);
    }

    // GET: api/auth/account
    [HttpGet("account")]
    [Authorize]
    [EndpointSummary("Pobranie profilu aktualnie zalogowanego administratora")]
    public async Task<ActionResult<AdminAccountDto>> GetCurrentAdmin()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idClaim is null || !int.TryParse(idClaim, out var adminId))
        {
            return Unauthorized();
        }

        var account = await _authService.GetAccountByIdAsync(adminId);
        if (account is null)
        {
            return NotFound(new { message = "Konto administratora nie zostało znalezione." });
        }

        return Ok(account);
    }

    // POST: api/auth/change-password
    [HttpPost("change-password")]
    [Authorize]
    [EndpointSummary("Zmiana hasła przez zalogowanego administratora")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idClaim is null || !int.TryParse(idClaim, out var adminId))
        {
            return Unauthorized();
        }

        try
        {
            var success = await _authService.ChangePasswordAsync(adminId, dto);
            if (!success)
            {
                return NotFound(new { message = "Konto administratora nie zostało znalezione." });
            }

            return Ok(new { message = "Hasło zostało pomyślnie zmienione." });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
