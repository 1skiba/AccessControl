using AccessControlApi.Entities.Enums;

namespace AccessControlApi.DTOs;

public record AccessEventDto(
    long Id,
    DateTime Timestamp,
    
    int? ReaderId,
    string? ReaderLocation,
    
    int? UserId,
    string? UserName,
    string? AccessGroupName,

    int? CardId,
    string ScannedCardUid,
    
    AccessResult AccessResult,
    DenyReason? DenyReason
);

public record AccessEventQueryDto(
    int? ReaderId = null,
    int? UserId = null,
    AccessResult? AccessResult = null,
    string? CardUid = null,
    DateTime? From = null,
    DateTime? To = null,
    int Page = 1,
    int PageSize = 20
);

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}