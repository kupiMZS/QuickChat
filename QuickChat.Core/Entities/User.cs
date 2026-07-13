using Microsoft.AspNetCore.Identity;

namespace QuickChat.Core.Entities
{
    public class User : IdentityUser<int>
    {
        public string DisplayName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastActiveAt { get; set; } = DateTime.UtcNow;
        public bool IsOnline { get; set; }
        
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
    }
}