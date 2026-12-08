using AccessControlApi.Data;
using AccessControlApi.DTOs;
using AccessControlApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Services;

public class AccessGroupService : IAccessGroupService
{
    private readonly AccessControlDbContext _db;

    public AccessGroupService(AccessControlDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<AccessGroupDto>> GetAllAsync()
    {
        return await _db.AccessGroups
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new AccessGroupDto(
                g.Id,
                g.Name,
                g.Readers
                    .OrderBy(r => r.Location)
                    .Select(r => new ReaderDto(r.Id, r.Location, r.SerialNumber))
                    .ToList(),
                g.Rules
                    .OrderBy(r => r.Day)
                    .ThenBy(r => r.StartTime)
                    .Select(r => new AccessRuleDto(r.Id, r.Day, r.StartTime, r.EndTime))
                    .ToList(),
                g.Users.Count
            ))
            .ToListAsync();
    }
    
    public async Task<AccessGroupDto?> GetByIdAsync(int id)
    {
        return await _db.AccessGroups
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new AccessGroupDto(
                g.Id,
                g.Name,
                g.Readers
                    .OrderBy(r => r.Location)
                    .Select(r => new ReaderDto(r.Id, r.Location, r.SerialNumber))
                    .ToList(),
                g.Rules
                    .OrderBy(r => r.Day)
                    .ThenBy(r => r.StartTime)
                    .Select(r => new AccessRuleDto(r.Id, r.Day, r.StartTime, r.EndTime))
                    .ToList(),
                g.Users.Count
            ))
            .FirstOrDefaultAsync();
    }
    
    public async Task<AccessGroupDto> CreateAsync(CreateAccessGroupDto dto)
    {
        var readers = await ResolveReadersAsync(dto.ReaderIds);

        var group = new AccessGroup
        {
            Name = dto.Name.Trim(),
            Readers = readers
        };

        _db.AccessGroups.Add(group);
        await _db.SaveChangesAsync();

        var readerDtos = readers
            .OrderBy(r => r.Location)
            .Select(r => new ReaderDto(r.Id, r.Location, r.SerialNumber))
            .ToList();

        return new AccessGroupDto(group.Id, group.Name, readerDtos, [], 0);
    }
    
    public async Task<AccessGroupDto?> UpdateAsync(int id, UpdateAccessGroupDto dto)
    {
        var group = await _db.AccessGroups
            .Include(g => g.Readers)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group is null)
            return null;

        var readers = await ResolveReadersAsync(dto.ReaderIds);

        group.Name = dto.Name.Trim();
        group.Readers.Clear();
        group.Readers.AddRange(readers);

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var group = await _db.AccessGroups.FindAsync(id);
        if (group is null)
            return false;

        _db.AccessGroups.Remove(group);
        await _db.SaveChangesAsync();

        return true;
    }

    private async Task<List<Reader>> ResolveReadersAsync(List<int>? readerIds)
    {
        if (readerIds is null || readerIds.Count == 0)
            return [];

        var distinctIds = readerIds.Distinct().ToList();
        var readers = await _db.Readers
            .Where(r => distinctIds.Contains(r.Id))
            .ToListAsync();

        if (readers.Count != distinctIds.Count)
            throw new InvalidOperationException("One or more specified readers do not exist.");

        return readers;
    }
}
