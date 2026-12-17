using System.ComponentModel.DataAnnotations;
using AccessControlApi.Entities.Enums;

namespace AccessControlApi.DTOs;

public record LoginDto(
    [Required(ErrorMessage = "Nazwa użytkownika jest wymagana")]
    string Username,
    
    [Required(ErrorMessage = "Hasło jest wymagane")]
    string Password
);

public record AuthResponseDto(
    string Token,
    string Username,
    string Fullname,
    AdminRole Role,
    bool MustChangePassword,
    DateTime ExpiresAt
);

public record AdminAccountDto(
    int Id,
    string Username,
    string Fullname,
    AdminRole Role,
    bool MustChangePassword,
    DateTime CreatedAt
);


public record CreateAdminAccountDto(
    [Required(ErrorMessage = "Nazwa użytkownika jest wymagana")]
    [StringLength(50, MinimumLength = 5, ErrorMessage = "Nazwa użytkownika może zawierać od 5 do 50 znaków")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Nazwa użytkownika może zawierać tylko litery i cyfry")]
    string Username,
    
    [Required(ErrorMessage = "Imię i nazwisko są wymagane")]
    [RegularExpression(@"^[\p{L}]{2,}(?:[ -][\p{L}]{2,})+$", ErrorMessage = "Wprowadź poprawne imię i nazwisko")]
    string Fullname,
    
    [Required(ErrorMessage = "Hasło jest wymagane")]
    [StringLength(30, MinimumLength = 8, ErrorMessage = "Hasło może zawierać od 8 do 30 znaków")]
    string Password,
    
    [Required(ErrorMessage = "Rola jest wymagana")]
    [EnumDataType(typeof(AdminRole), ErrorMessage = "Nieprawidłowa rola administratora.")]
    AdminRole Role
);

public record ChangePasswordDto(
    [Required(ErrorMessage = "Aktualne hasło jest wymagane")]
    string CurrentPassword,
    
    [Required(ErrorMessage = "Nowe hasło jest wymagane")]
    [StringLength(30, MinimumLength = 8, ErrorMessage = "Nowe hasło może zawierać od 8 do 30 znaków")]
    string NewPassword
);
    