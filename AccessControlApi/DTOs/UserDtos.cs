using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;


public record UserDto(int Id, string Name, DateTime CreatedAt, int? AccessGroupId, string? AccessGroupName, List<string> CardsUids);

public record CreateUserDto(
    [Required(ErrorMessage = "Imię i nazwisko są wymagane")]
    [MaxLength(50, ErrorMessage = "Imię i nazwisko nie może przekraczać 50 znaków")]
    [RegularExpression(@"^[\p{L}]{2,}(?:[ -][\p{L}]{2,})+$", ErrorMessage = "Wprowadź poprawne imię i nazwisko (np. Jan Kowalski)")]
    string Name,
    int? AccessGroupId
);

public record UpdateUserDto(
    [Required(ErrorMessage = "Imię i nazwisko są wymagane")]
    [MaxLength(50, ErrorMessage = "Imię i nazwisko nie może przekraczać 50 znaków")]
    [RegularExpression(@"^[\p{L}]{2,}(?:[ -][\p{L}]{2,})+$", ErrorMessage = "Wprowadź poprawne imię i nazwisko (np. Jan Kowalski)")]
    string Name,
    int? AccessGroupId
);
