using System.ComponentModel.DataAnnotations;
using AccessControlApi.DTOs;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReadersController : ControllerBase
{
    private readonly IReaderService _readerService;

    public ReadersController(IReaderService readerService)
    {
        _readerService = readerService;
    }

    // GET: api/readers
    [HttpGet]
    [EndpointSummary("Get all readers")]
    public async Task<ActionResult<List<ReaderDto>>> GetAll()
    {
        var readers = await _readerService.GetAllAsync();
        return Ok(readers);
    }

    // GET: api/readers/5
    [HttpGet("{id:int}")]
    [EndpointSummary("Get reader by ID")]
    public async Task<ActionResult<ReaderDto>> GetById(int id)
    {
        var reader = await _readerService.GetAsync(id);
        if (reader is null)
        {
            return NotFound(new { message = $"Czytnik o ID {id} nie istnieje." });
        }

        return Ok(reader);
    }

    // GET: api/readers/by-serial/20500D2A9EC8
    [HttpGet("by-serial/{serialNumber}")]
    [EndpointSummary("Get reader by serial number")]
    public async Task<ActionResult<ReaderDto>> GetBySerialNumber(string serialNumber)
    {
        var reader = await _readerService.GetBySerialNumberAsync(serialNumber);
        if (reader is null)
        {
            return NotFound(new { message = $"Czytnik o numerze seryjnym '{serialNumber}' nie istnieje." });
        }

        return Ok(reader);
    }

    // POST: api/readers
    [HttpPost]
    [EndpointSummary("Create reader")]
    public async Task<ActionResult<ReaderDto>> Create([FromBody] CreateReaderDto dto)
    {
        try
        {
            var created = await _readerService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Czytnik o podanym numerze seryjnym już istnieje." });
        }
    }

    // PUT: api/readers/5
    [HttpPut("{id:int}")]
    [EndpointSummary("Update reader")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReaderDto dto)
    {
        try
        {
            var updated = await _readerService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound(new { message = $"Czytnik o ID {id} nie istnieje." });
            }

            return NoContent();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Czytnik o podanym numerze seryjnym już istnieje." });
        }
    }

    // DELETE: api/readers/5
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete reader")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _readerService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"Czytnik o ID {id} nie istnieje." });
        }

        return NoContent();
    }
}