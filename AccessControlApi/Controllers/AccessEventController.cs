using AccessControlApi.DTOs;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessControlApi.Controllers;

[Authorize]
[ApiController]
[Route("api/events")]
public class AccessEventsController : ControllerBase
{
    private readonly IAccessEventService _eventService;

    public AccessEventsController(IAccessEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    [EndpointSummary("Get all paged events")]
    public async Task<ActionResult<PagedResult<AccessEventDto>>> GetAll([FromQuery] AccessEventQueryDto query)
    {
        var result = await _eventService.GetAllAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<AccessEventDto>> GetById(long id)
    {
        var accessEvent = await _eventService.GetByIdAsync(id);
        return accessEvent is null ? NotFound() : Ok(accessEvent);
    }
}