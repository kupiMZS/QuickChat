namespace QuickChat.Core.DTOs;

public sealed record MessageDto(
    int Id,
    string Content,
    DateTime SentAt,
    int UserId,
    string DisplayName,
    int RoomId);
