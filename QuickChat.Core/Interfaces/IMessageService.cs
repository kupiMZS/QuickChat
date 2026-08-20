using QuickChat.Core.DTOs;

namespace QuickChat.Core.Interfaces;

public interface IMessageService
{
    Task<PagedResult<MessageDto>> GetRoomMessagesAsync(
        int roomId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task InvalidateRoomMessagesAsync(
        int roomId,
        CancellationToken cancellationToken = default);
}
