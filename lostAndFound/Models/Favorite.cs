
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace lostAndFound.Models
{
    public class Favorite
    {
        [Key]
        public int FavoriteId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ItemId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

       
        public IdentityUser User { get; set; } = null!;

        public Item Item { get; set; } = null!;
    }
}
