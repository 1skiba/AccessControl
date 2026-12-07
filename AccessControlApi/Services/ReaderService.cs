using System.ComponentModel.DataAnnotations;
using AccessControlApi.Data;
using AccessControlApi.DTOs;
using AccessControlApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Services;

public class ReaderService : IReaderService
{
    private readonly AccessControlDbContext _db;

    public ReaderService(AccessControlDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<ReaderDto>> GetAllAsync()
    {
        return await _db.Readers
            .OrderBy(r => r.Location)
            .Select(r => new ReaderDto(
                r.Id,
                r.Location,
                r.SerialNumber))
            .ToListAsync();
    }
    public async Task<ReaderDto?> GetAsync(int id)
    {
        return await _db.Readers
            .Where(r => r.Id == id)
            .Select(r => new ReaderDto(
                r.Id,
                r.Location,
                r.SerialNumber))
            .FirstOrDefaultAsync();
    }
    public async Task<ReaderDto?> GetBySerialNumberAsync(string serialNumber)
    {
        var normalized = serialNumber.Trim();
        return await _db.Readers
            .Where(r => r.SerialNumber == normalized)
            .Select(r => new ReaderDto(
                r.Id,
                r.Location,
                r.SerialNumber))
            .FirstOrDefaultAsync();
    }
    public async Task<ReaderDto> CreateAsync(CreateReaderDto dto)
    {
        var serial = dto.SerialNumber.Trim();
        await EnsureSerialNumberUniqueAsync(serial);

        var reader = new Reader
        {
            Location = dto.Location.Trim(),
            SerialNumber = serial
        };

        _db.Readers.Add(reader);
        await _db.SaveChangesAsync();

        return (await GetAsync(reader.Id))!;
    }

    public async Task<bool> UpdateAsync(int id, UpdateReaderDto dto)
    {
        var reader = await _db.Readers.FindAsync(id);
        if (reader is null)
        {
            return false;
        }

        var serial = dto.SerialNumber.Trim();
        await EnsureSerialNumberUniqueAsync(serial, excludeReaderId: id);

        reader.Location = dto.Location.Trim();
        reader.SerialNumber = serial;

        await _db.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var reader = await _db.Readers.FindAsync(id);
        if (reader is null)
        {
            return false;
        }

        _db.Readers.Remove(reader);
        await _db.SaveChangesAsync();
        return true;
    }
    
    private async Task EnsureSerialNumberUniqueAsync(string serialNumber, int? excludeReaderId = null)
        {
            var exists = await _db.Readers.AnyAsync(r =>
                r.SerialNumber == serialNumber &&
                (excludeReaderId == null || r.Id != excludeReaderId));
    
            if (exists)
            {
                throw new ValidationException("A reader with this Serial Number already exists.");
            }
        }
}