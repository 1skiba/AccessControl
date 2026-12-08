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
    string Name,
    List<int>? ReaderIds = null
);

public record UpdateAccessGroupDto(
    [Required(ErrorMessage = "Nazwa grupy jest wymagana.")]
    string Name,
    List<int>? ReaderIds = null
);