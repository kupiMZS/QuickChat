namespace QuickChat.Core.Entities
{
    public class UserRoom
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;
        
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastReadAt { get; set; }
    }
}