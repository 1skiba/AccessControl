using System.ComponentModel.DataAnnotations;
using AccessControlApi.DTOs;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessControlApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: api/users
    [HttpGet]
    [EndpointSummary("Get all users")]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    // GET: api/users/5
    [HttpGet("{id:int}")]
    [EndpointSummary("Get user by ID")]
    public async Task<ActionResult<UserDto>> GetById(int id)
    {
        var user = await _userService.GetAsync(id);
        if (user is null)
        {
            return NotFound(new { message = $"Użytkownik o ID {id} nie istnieje." });
        }

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    [EndpointSummary("Create user")]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto dto)
    {
        try
        {
            var created = await _userService.CreateAsync(dto);
            // 201 Created
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/users/5
    [HttpPut("{id:int}")]
    [EndpointSummary("Update user")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        try
        {
            var updated = await _userService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound(new { message = $"Użytkownik o ID {id} nie istnieje." });
            }

            return NoContent(); // 204
        }
        catch (ValidationException ex)
        {
            // 400 Bad Request
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/users/5
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete user")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _userService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Użytkownik o ID {id} nie istnieje." });
        }

        return NoContent(); // Status 204
    }
}