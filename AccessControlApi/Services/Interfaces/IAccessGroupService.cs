using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface IAccessGroupService
{
    Task<List<AccessGroupDto>> GetAllAsync();
    Task<AccessGroupDto?> GetByIdAsync(int id);
    Task<AccessGroupDto> CreateAsync(CreateAccessGroupDto dto);
    Task<AccessGroupDto?> UpdateAsync(int id, UpdateAccessGroupDto dto);
    Task<bool> DeleteAsync(int id);
}