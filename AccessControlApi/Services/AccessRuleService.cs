using AccessControlApi.Data;
using AccessControlApi.DTOs;
using AccessControlApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Services;

public class AccessRuleService : IAccessRuleService
{
    private readonly AccessControlDbContext _db;

    public AccessRuleService(AccessControlDbContext db)
    {
        _db = db;
    }

    public async Task<AccessRuleDto?> CreateAsync(int groupId, CreateAccessRuleDto dto)
    {
        var groupExists = await _db.AccessGroups.AnyAsync(g => g.Id == groupId);
        if (!groupExists)
            return null;

        var day = dto.Day!.Value;
        var start = dto.StartTime!.Value;
        var end = dto.EndTime!.Value;

        if (await HasOverlappingRuleAsync(groupId, day, start, end))
            throw new InvalidOperationException("Access rule overlaps with an existing schedule on this day.");

        var rule = new AccessRule
        {
            AccessGroupId = groupId,
            Day = day,
            StartTime = start,
            EndTime = end
        };

        _db.AccessRules.Add(rule);
        await _db.SaveChangesAsync();

        return MapToDto(rule);
    }

    public async Task<AccessRuleDto?> UpdateAsync(int groupId, int ruleId, UpdateAccessRuleDto dto)
    {
        var rule = await _db.AccessRules
            .FirstOrDefaultAsync(r => r.Id == ruleId && r.AccessGroupId == groupId);

        if (rule is null)
            return null;

        var day = dto.Day!.Value;
        var start = dto.StartTime!.Value;
        var end = dto.EndTime!.Value;

        if (await HasOverlappingRuleAsync(groupId, day, start, end, excludeRuleId: ruleId))
            throw new InvalidOperationException("Access rule overlaps with an existing schedule on this day.");

        rule.Day = day;
        rule.StartTime = start;
        rule.EndTime = end;

        await _db.SaveChangesAsync();

        return MapToDto(rule);
    }

    public async Task<bool> DeleteAsync(int groupId, int ruleId)
    {
        var rule = await _db.AccessRules
            .FirstOrDefaultAsync(r => r.Id == ruleId && r.AccessGroupId == groupId);

        if (rule is null)
            return false;

        _db.AccessRules.Remove(rule);
        await _db.SaveChangesAsync();

        return true;
    }

    private async Task<bool> HasOverlappingRuleAsync(
        int groupId,
        DayOfWeek day,
        TimeOnly start,
        TimeOnly end,
        int? excludeRuleId = null)
    {
        return await _db.AccessRules.AnyAsync(r =>
            r.AccessGroupId == groupId &&
            r.Day == day &&
            (excludeRuleId == null || r.Id != excludeRuleId) &&
            start < r.EndTime &&
            end > r.StartTime);
    }

    private static AccessRuleDto MapToDto(AccessRule rule) =>
        new(rule.Id, rule.Day, rule.StartTime, rule.EndTime);
}