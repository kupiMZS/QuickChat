using Microsoft.AspNetCore.Identity;

namespace QuickChat.Core.Entities
{
    public class Role : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}