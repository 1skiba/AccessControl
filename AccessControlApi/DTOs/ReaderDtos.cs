using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;


public record ReaderDto(
    int Id,
    string Location,
    string SerialNumber
);

public record CreateReaderDto(
    [Required(ErrorMessage = "Lokalizacja czytnika jest wymagana")]
    [MaxLength(50, ErrorMessage = "Lokalizacja czytnika nie może przekraczać 50 znaków")]
    string Location,

    [Required(ErrorMessage = "Numer seryjny czytnika jest wymagany")]
    [MaxLength(50, ErrorMessage = "Numer seryjny czytnika nie może przekraczać 50 znaków")]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Numer seryjny może zawierać tylko cyfry i wielkie litery.")]
    string SerialNumber
);

public record UpdateReaderDto(
    [Required(ErrorMessage = "Lokalizacja czytnika jest wymagana")]
    [MaxLength(50, ErrorMessage = "Lokalizacja czytnika nie może przekraczać 50 znaków")]
    string Location,

    [Required(ErrorMessage = "Numer seryjny czytnika jest wymagany")]
    [MaxLength(50, ErrorMessage = "Numer seryjny czytnika nie może przekraczać 50 znaków")]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Numer seryjny może zawierać tylko cyfry i wielkie litery.")]
    string SerialNumber
);
