
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace lostAndFound.Models
{
    public class Item
    {
        [Key]
        public int ItemId { get; set; }

        
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime DateOccurred { get; set; }

        public string ItemType { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        
        public IdentityUser User { get; set; } = null!;

        public ICollection<ItemImage> ItemImages { get; set; }
            = new List<ItemImage>();

        public ICollection<Favorite> Favorites { get; set; }
            = new List<Favorite>();
    }
}
