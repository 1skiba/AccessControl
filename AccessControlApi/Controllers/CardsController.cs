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
public class CardsController: ControllerBase
{
    private readonly ICardService _cardService;

    public CardsController(ICardService cardService)
    {
        _cardService = cardService;
    }
    
    [HttpGet]
    [EndpointSummary("Get all cards")]
    public async Task<ActionResult<List<CardDto>>> GetAll()
    {
        var cards = await _cardService.GetAllAsync();
        return Ok(cards);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get card by id")]
    public async Task<ActionResult<CardDto>> GetById(int id)
    {
        var card = await _cardService.GetAsync(id);
        if (card is null)
        {
            return NotFound();
        }

        return Ok(card);
    }

    [HttpGet("by-uid/{uid}")]
    [EndpointSummary("Get card by UID")]
    public async Task<ActionResult<CardDto>> GetByUid(string uid)
    {
        var card = await _cardService.GetByUidAsync(uid);
        if (card is null)
        {
            return NotFound();
        }

        return Ok(card);
    }

    [HttpPost]
    [EndpointSummary("Create card")]
    public async Task<ActionResult<CardDto>> Create([FromBody] CreateCardDto dto)
    {
        try
        {
            var created = await _cardService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Karta o podanym numerze UID już istnieje w systemie." });
        }
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update card")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCardDto dto)
    {
        try
        {
            var updated = await _cardService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete card")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _cardService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}