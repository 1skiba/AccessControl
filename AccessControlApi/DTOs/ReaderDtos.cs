using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;


public record ReaderDto(
    int Id,
    string Location,
    string SerialNumber
);

public record CreateReaderDto(
    [Required(ErrorMessage = "Lokalizacja jest wymagana")]
    string Location,

    [Required(ErrorMessage = "Numer seryjny jest wymagany")]
    string SerialNumber
);

public record UpdateReaderDto(
    [Required(ErrorMessage = "Lokalizacja jest wymagana")]
    string Location,

    [Required(ErrorMessage = "Numer seryjny jest wymagany")]
    string SerialNumber
);
