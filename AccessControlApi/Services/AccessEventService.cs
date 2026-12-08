using AccessControlApi.Data;
using AccessControlApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Services;

public class AccessEventService : IAccessEventService
{
    private readonly AccessControlDbContext _db;

    public AccessEventService(AccessControlDbContext db)
    {
        _db = db;
    }
    
    public async Task<PagedResult<AccessEventDto>> GetAllAsync(AccessEventQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize switch
        {
            < 1 => 20,
            > 100 => 100,
            _ => query.PageSize
        };

        var eventsQuery = _db.Events.AsNoTracking();

        if (query.ReaderId.HasValue)
            eventsQuery = eventsQuery.Where(e => e.ReaderId == query.ReaderId.Value);

        if (query.UserId.HasValue)
            eventsQuery = eventsQuery.Where(e => e.UserId == query.UserId.Value);

        if (query.AccessResult.HasValue)
            eventsQuery = eventsQuery.Where(e => e.AccessResult == query.AccessResult.Value);

        if (!string.IsNullOrWhiteSpace(query.CardUid))
        {
            var uid = query.CardUid.Trim();
            eventsQuery = eventsQuery.Where(e => e.ScannedCardUid.Contains(uid));
        }

        if (query.From.HasValue)
            eventsQuery = eventsQuery.Where(e => e.Timestamp >= query.From.Value);

        if (query.To.HasValue)
            eventsQuery = eventsQuery.Where(e => e.Timestamp <= query.To.Value);

        var totalCount = await eventsQuery.CountAsync();

        var items = await eventsQuery
            .OrderByDescending(e => e.Timestamp)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new AccessEventDto(
                e.Id,
                e.Timestamp,
                e.ReaderId,
                e.Reader != null ? e.Reader.Location : null,
                e.UserId,
                e.User != null ? e.User.Name : null,
                e.User != null && e.User.AccessGroup != null ? e.User.AccessGroup.Name : null,
                e.CardId,
                e.ScannedCardUid,
                e.AccessResult,
                e.DenyReason
            ))
            .ToListAsync();

        return new PagedResult<AccessEventDto>(items, totalCount, page, pageSize);
    }
    
    public async Task<AccessEventDto?> GetByIdAsync(long id)
    {
        return await _db.Events
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new AccessEventDto(
                e.Id,
                e.Timestamp,
                e.ReaderId,
                e.Reader != null ? e.Reader.Location : null,
                e.UserId,
                e.User != null ? e.User.Name : null,
                e.User != null && e.User.AccessGroup != null ? e.User.AccessGroup.Name : null,
                e.CardId,
                e.ScannedCardUid,
                e.AccessResult,
                e.DenyReason
            ))
            .FirstOrDefaultAsync();
    }
    
}