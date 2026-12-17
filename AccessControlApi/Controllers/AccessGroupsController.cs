using AccessControlApi.DTOs;
using AccessControlApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessControlApi.Controllers;

[Authorize]
[ApiController]
[Route("api/access-groups")]
public class AccessGroupsController : ControllerBase
{
    private readonly IAccessGroupService _groupService;
    private readonly IAccessRuleService _ruleService;
    
    public AccessGroupsController(IAccessGroupService groupService, IAccessRuleService ruleService)
    {
        _groupService = groupService;
        _ruleService = ruleService;
    }
    
    [HttpGet]
    [EndpointSummary("Get all access groups")]
    public async Task<ActionResult<List<AccessGroupDto>>> GetAll()
    {
        var groups = await _groupService.GetAllAsync();
        return Ok(groups);
    }
    
    [HttpGet("{id:int}")]
    [EndpointSummary("Get access group by id")]
    public async Task<ActionResult<AccessGroupDto>> GetById(int id)
    {
        var group = await _groupService.GetByIdAsync(id);
        return group is null ? NotFound() : Ok(group);
    }
    
    [HttpPost]
    [EndpointSummary("Create new access group")]
    public async Task<ActionResult<AccessGroupDto>> Create(CreateAccessGroupDto dto)
    {
        try
        {
            var created = await _groupService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{id:int}")]
    [EndpointSummary("Update access group")]
    public async Task<ActionResult<AccessGroupDto>> Update(int id, UpdateAccessGroupDto dto)
    {
        try
        {
            var updated = await _groupService.UpdateAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete access group")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _groupService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
    
    // endpointy reguł dostępu:
    
    [HttpPost("{groupId:int}/rules")]
    [EndpointSummary("Add access rule")]
    public async Task<ActionResult<AccessRuleDto>> AddRule(int groupId, CreateAccessRuleDto dto)
    {
        try
        {
            var created = await _ruleService.CreateAsync(groupId, dto);
            return created is null
                ? NotFound(new { message = $"Access group with ID {groupId} was not found." })
                : StatusCode(StatusCodes.Status201Created, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpPut("{groupId:int}/rules/{ruleId:int}")]
    [EndpointSummary("Update access rule")]
    public async Task<ActionResult<AccessRuleDto>> UpdateRule(int groupId, int ruleId, UpdateAccessRuleDto dto)
    {
        try
        {
            var updated = await _ruleService.UpdateAsync(groupId, ruleId, dto);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpDelete("{groupId:int}/rules/{ruleId:int}")]
    [EndpointSummary("Delete access rule")]
    public async Task<IActionResult> DeleteRule(int groupId, int ruleId)
    {
        var deleted = await _ruleService.DeleteAsync(groupId, ruleId);
        return deleted ? NoContent() : NotFound();
    }
}