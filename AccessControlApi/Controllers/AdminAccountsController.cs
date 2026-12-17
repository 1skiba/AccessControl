using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using AccessControlApi.DTOs;
using AccessControlApi.Entities.Enums;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessControlApi.Controllers;

[ApiController]
[Route("api/admin-accounts")]
[Authorize(Roles = nameof(AdminRole.SuperAdmin))]
public class AdminAccountsController : ControllerBase
{
    private readonly IAuthService _authService;

    public AdminAccountsController(IAuthService authService)
    {
        _authService = authService;
    }

    // GET: api/admin-accounts
    [HttpGet]
    [EndpointSummary("Get all admin accounts")]
    public async Task<ActionResult<List<AdminAccountDto>>> GetAll()
    {
        var accounts = await _authService.GetAllAccountsAsync();
        return Ok(accounts);
    }

    // GET: api/admin-accounts/5
    [HttpGet("{id:int}")]
    [EndpointSummary("Get admin by ID")]
    public async Task<ActionResult<AdminAccountDto>> GetById(int id)
    {
        var account = await _authService.GetAccountByIdAsync(id);
        if (account is null)
        {
            return NotFound(new { message = $"Konto administratora o ID {id} nie istnieje." });
        }

        return Ok(account);
    }

    // POST: api/admin-accounts
    [HttpPost]
    [EndpointSummary("Create new admin account")]
    public async Task<ActionResult<AdminAccountDto>> Create([FromBody] CreateAdminAccountDto dto)
    {
        try
        {
            var created = await _authService.CreateAccountAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/admin-accounts/5
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete admin account")]
    public async Task<IActionResult> Delete(int id)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(idClaim, out var currentAdminId) && currentAdminId == id)
        {
            return BadRequest(new { message = "Nie możesz usunąć konta, na które jesteś aktualnie zalogowany." });
        }

        var deleted = await _authService.DeleteAccountAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Konto administratora o ID {id} nie istnieje." });
        }

        return NoContent();
    }
}
