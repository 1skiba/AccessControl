using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AccessControlApi.Data;
using AccessControlApi.DTOs;
using AccessControlApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AccessControlApi.Services;

public class AuthService : IAuthService
{
    private readonly AccessControlDbContext _db;
    private readonly IConfiguration _config;
    
    public AuthService(AccessControlDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }
    
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var username = dto.Username.Trim();
        var account = await _db.AdminAccounts.FirstOrDefaultAsync(a => a.Username == username);

        if (account is null)
            return null;

        // Weryfikacja hasła BCryptem
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, account.PasswordHash))
            return null;

        var (token, expiresAt) = GenerateJwtToken(account);

        return new AuthResponseDto(
            token,
            account.Username,
            account.Fullname,
            account.Role,
            account.MustChangePassword,
            expiresAt
        );
    }
    
    public async Task<bool> ChangePasswordAsync(int adminId, ChangePasswordDto dto)
    {
        var account = await _db.AdminAccounts.FindAsync(adminId);
        if (account is null)
            return false;

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, account.PasswordHash))
            throw new ValidationException("Aktualne hasło jest nieprawidłowe.");

        account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        account.MustChangePassword = false;
        await _db.SaveChangesAsync();

        return true;
    }
    
    public async Task<List<AdminAccountDto>> GetAllAccountsAsync()
    {
        return await _db.AdminAccounts
            .AsNoTracking()
            .OrderBy(a => a.Username)
            .Select(a => new AdminAccountDto(a.Id, a.Username, a.Fullname, a.Role, a.MustChangePassword, a.CreatedAt))
            .ToListAsync();
    }
    
    public async Task<AdminAccountDto?> GetAccountByIdAsync(int id)
    {
        return await _db.AdminAccounts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AdminAccountDto(a.Id, a.Username, a.Fullname, a.Role, a.MustChangePassword, a.CreatedAt))
            .FirstOrDefaultAsync();
    }
    
    public async Task<AdminAccountDto> CreateAccountAsync(CreateAdminAccountDto dto)
    {
        var username = dto.Username.Trim();

        var exists = await _db.AdminAccounts.AnyAsync(a => a.Username == username);
        if (exists)
            throw new ValidationException("Konto o podanej nazwie użytkownika już istnieje.");

        var account = new AdminAccount
        {
            Username = username,
            Fullname = dto.Fullname.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            MustChangePassword = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.AdminAccounts.Add(account);
        await _db.SaveChangesAsync();

        return new AdminAccountDto(account.Id, account.Username, account.Fullname, account.Role, account.MustChangePassword, account.CreatedAt);
    }
    
    public async Task<bool> DeleteAccountAsync(int id)
    {
        var account = await _db.AdminAccounts.FindAsync(id);
        if (account is null)
            return false;

        _db.AdminAccounts.Remove(account);
        await _db.SaveChangesAsync();

        return true;
    }
    
    private (string Token, DateTime ExpiresAt) GenerateJwtToken(AdminAccount account)
    {
        var secret = _config["Jwt:Secret"]
                     ?? throw new InvalidOperationException("Brak klucza Jwt:Secret w konfiguracji.");
        var issuer = _config["Jwt:Issuer"] ?? "AccessControlApi";
        var audience = _config["Jwt:Audience"] ?? "AccessControlApi";
        var expiryHours = int.TryParse(_config["Jwt:ExpiryHours"], out var h) ? h : 8;

        var expiresAt = DateTime.UtcNow.AddHours(expiryHours);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.Username),
            new(ClaimTypes.Role, account.Role.ToString()),
            new("fullname", account.Fullname),
            new("must_change_password", account.MustChangePassword.ToString().ToLowerInvariant())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}