using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface ICardService
{
    Task<List<CardDto>> GetAllAsync();
    Task<CardDto?> GetAsync(int id);
    Task<CardDto?> GetByUidAsync(string uid);
    Task<CardDto> CreateAsync(CreateCardDto dto);
    Task<bool> UpdateAsync(int id, UpdateCardDto dto);
    Task<bool> DeleteAsync(int id);
}