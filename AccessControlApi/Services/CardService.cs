using System.ComponentModel.DataAnnotations;
using AccessControlApi.Data;
using AccessControlApi.DTOs;
using AccessControlApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AccessControlApi.Services;

public class CardService : ICardService
{
    private readonly AccessControlDbContext _db;

    public CardService(AccessControlDbContext db)
    {
        _db = db;
    }
    
    public async Task<List<CardDto>> GetAllAsync()
    {
        return await _db.Cards
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CardDto(
                c.Id,
                c.Uid,
                c.IsActive,
                c.CreatedAt,
                c.UserId,
                c.User != null ? c.User.Name : null
            ))
            .ToListAsync();
    }
    
    public async Task<CardDto?> GetAsync(int id)
    {
        return await _db.Cards
            .Where(c => c.Id == id)
            .Select(c => new CardDto(
                c.Id,
                c.Uid,
                c.IsActive,
                c.CreatedAt,
                c.UserId,
                c.User != null ? c.User.Name : null
            ))
            .FirstOrDefaultAsync();
    }
    
    public async Task<CardDto?> GetByUidAsync(string uid)
    {
        var normalizedUid = NormalizeUid(uid);

        return await _db.Cards
            .Where(c => c.Uid == normalizedUid)
            .Select(c => new CardDto(
                c.Id,
                c.Uid,
                c.IsActive,
                c.CreatedAt,
                c.UserId,
                c.User != null ? c.User.Name : null
            ))
            .FirstOrDefaultAsync();
    }
    
    public async Task<CardDto> CreateAsync(CreateCardDto dto)
    {
        var normalizedUid = NormalizeUid(dto.Uid);

        if (string.IsNullOrWhiteSpace(normalizedUid))
        {
            throw new ValidationException("UID karty nie może być puste.");
        }

        var uidExists = await _db.Cards.AnyAsync(c => c.Uid == normalizedUid);
        if (uidExists)
        {
            throw new ValidationException("Karta o podanym numerze UID już istnieje w systemie.");
        }

        string? userName = null;
        if (dto.UserId.HasValue)
        {
            var user = await _db.Users
                .Where(u => u.Id == dto.UserId.Value)
                .Select(u => new { u.Id, u.Name })
                .FirstOrDefaultAsync();

            if (user is null)
            {
                throw new ValidationException($"Użytkownik o ID {dto.UserId.Value} nie istnieje.");
            }

            userName = user.Name;
        }

        var card = new Card
        {
            Uid = normalizedUid,
            UserId = dto.UserId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _db.Cards.Add(card);
        await _db.SaveChangesAsync();

        return new CardDto(
            card.Id,
            card.Uid,
            card.IsActive,
            card.CreatedAt,
            card.UserId,
            userName
        );
    }
    
    public async Task<bool> UpdateAsync(int id, UpdateCardDto dto)
    {
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card is null)
        {
            return false;
        }

        if (dto.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId.Value);
            if (!userExists)
            {
                throw new ValidationException($"Użytkownik o ID {dto.UserId.Value} nie istnieje.");
            }
        }

        card.UserId = dto.UserId;
        card.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        var card = await _db.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card is null)
        {
            return false;
        }

        _db.Cards.Remove(card);
        await _db.SaveChangesAsync();
        return true;
    }
    
    private static string NormalizeUid(string uid)
    {
        return uid
            .Trim()
            .Replace(":", "")
            .Replace("-", "")
            .Replace(" ", "")
            .ToUpperInvariant();
    }
}