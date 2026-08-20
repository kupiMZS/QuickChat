namespace QuickChat.Core.Interfaces;

public interface IAiService
{
    /// <summary>
    /// Generates a smart reply suggestion for a given message
    /// </summary>
    /// <param name="message">The message to reply to</param>
    /// <returns>A suggested reply, or null if generation fails</returns>
    Task<string?> GenerateSmartReplyAsync(string message);

    /// <summary>
    /// Generates several reply options using recent conversation context.
    /// </summary>
    Task<IReadOnlyList<SmartReplySuggestion>> GenerateSmartRepliesAsync(
        IReadOnlyList<string> messages,
        CancellationToken cancellationToken = default);

    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}

public sealed record SmartReplySuggestion(string Tone, string Text);
