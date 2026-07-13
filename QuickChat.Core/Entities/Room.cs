namespace QuickChat.Core.Entities
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CreatedByUserId { get; set; }
        public bool IsPrivate { get; set; }
        
        public User CreatedByUser { get; set; } = null!;
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<UserRoom> UserRooms { get; set; } = new List<UserRoom>();
    }
}