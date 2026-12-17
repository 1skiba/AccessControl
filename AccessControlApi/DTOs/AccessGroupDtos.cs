using System.ComponentModel.DataAnnotations;

namespace AccessControlApi.DTOs;

public record AccessGroupDto(
    int Id,
    string Name,
    List<ReaderDto> Readers,
    List<AccessRuleDto> Rules,
    int UsersCount
);

public record CreateAccessGroupDto(
    [Required(ErrorMessage = "Nazwa grupy jest wymagana.")]
    [RegularExpression(@"^[\p{L}0-9]+(?: [\p{L}0-9]+)*$", ErrorMessage = "Nazwa grupy może zawierać tylko litery i cyfry (słowa mogą być oddzielone pojedynczą spacją).")]
    string Name,
    List<int>? ReaderIds = null
): IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReaderIds != null && ReaderIds.Any(id => id <= 0))
        {
            yield return new ValidationResult(
                "Identyfikatory czytników muszą być liczbami dodatnimi większymi od zera.",
                [nameof(ReaderIds)]
            );
        }
    }
}

public record UpdateAccessGroupDto(
    [Required(ErrorMessage = "Nazwa grupy jest wymagana.")]
    [RegularExpression(@"^[\p{L}0-9]+(?: [\p{L}0-9]+)*$", ErrorMessage = "Nazwa grupy może zawierać tylko litery i cyfry (słowa mogą być oddzielone pojedynczą spacją).")]
    string Name,
    List<int>? ReaderIds = null
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReaderIds != null && ReaderIds.Any(id => id <= 0))
        {
            yield return new ValidationResult(
                "Identyfikatory czytników muszą być liczbami dodatnimi większymi od zera.",
                [nameof(ReaderIds)]
            );
        }
    }
}