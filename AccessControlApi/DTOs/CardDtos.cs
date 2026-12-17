using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;

public record CardDto(
    int Id,
    string Uid,
    bool IsActive,
    DateTime CreatedAt,
    int? UserId,
    string? UserName
);

public record CreateCardDto(
    [Required]
    [MaxLength(8, ErrorMessage = "Numer karty nie może przekraczać 8 znaków")]
    string Uid,
    int? UserId = null,
    bool IsActive = true
);

public record UpdateCardDto(
    int? UserId,
    bool IsActive
);