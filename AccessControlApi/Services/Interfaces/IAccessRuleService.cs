using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface IAccessRuleService
{
    Task<AccessRuleDto?> CreateAsync(int groupId, CreateAccessRuleDto dto);
    Task<AccessRuleDto?> UpdateAsync(int groupId, int ruleId, UpdateAccessRuleDto dto);
    Task<bool> DeleteAsync(int groupId, int ruleId);
}