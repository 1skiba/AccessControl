using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface IReaderService
{
    Task<List<ReaderDto>> GetAllAsync();
    Task<ReaderDto?> GetAsync(int id);
    Task<ReaderDto?> GetBySerialNumberAsync(string serialNumber);
    Task<ReaderDto> CreateAsync(CreateReaderDto dto);
    Task<bool> UpdateAsync(int id, UpdateReaderDto dto);
    Task<bool> DeleteAsync(int id);
}