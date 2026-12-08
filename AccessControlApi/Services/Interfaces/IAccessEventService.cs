using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface IAccessEventService
{
    Task<PagedResult<AccessEventDto>> GetAllAsync(AccessEventQueryDto query);
    Task<AccessEventDto?> GetByIdAsync(long id);
}