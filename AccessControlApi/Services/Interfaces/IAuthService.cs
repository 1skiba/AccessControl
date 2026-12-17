using AccessControlApi.DTOs;

namespace AccessControlApi.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int adminId, ChangePasswordDto dto);
    
    Task<List<AdminAccountDto>> GetAllAccountsAsync();
    Task<AdminAccountDto?> GetAccountByIdAsync(int id);
    Task<AdminAccountDto> CreateAccountAsync(CreateAdminAccountDto dto);
    Task<bool> DeleteAccountAsync(int id);
}