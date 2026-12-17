using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;

public record AccessRuleDto(
    int Id,
    DayOfWeek Day,
    TimeOnly StartTime,
    TimeOnly EndTime
);

public record CreateAccessRuleDto(
    [Required(ErrorMessage = "Dzień tygodnia jest wymagany")]
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Nieprawidłowy dzień tygodnia")]
    DayOfWeek? Day,

    [Required(ErrorMessage = "Godzina rozpoczęcia jest wymagana")]
    TimeOnly? StartTime,

    [Required(ErrorMessage = "Godzina zakończenia jest wymagana")]
    TimeOnly? EndTime
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime.HasValue && EndTime.HasValue && EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Godzina zakończenia musi być późniejsza niż godzina rozpoczęcia.",
                [nameof(EndTime)]
            );
        }
    }
}

public record UpdateAccessRuleDto(
    [Required(ErrorMessage = "Dzień tygodnia jest wymagany")]
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Nieprawidłowy dzień tygodnia")]
    DayOfWeek? Day,

    [Required(ErrorMessage = "Godzina rozpoczęcia jest wymagana")]
    TimeOnly? StartTime,

    [Required(ErrorMessage = "Godzina zakończenia jest wymagana")]
    TimeOnly? EndTime
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime.HasValue && EndTime.HasValue && EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "Godzina zakończenia musi być późniejsza niż godzina rozpoczęcia.",
                [nameof(EndTime)]
            );
        }
    }
}