namespace QuickChat.Core.DTOs;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Data,
    int? NextCursor,
    bool HasMore);

