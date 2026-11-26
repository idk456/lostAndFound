using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace lostAndFound.Models
{
    public class ItemImage
    {
        [Key]
        public int ImageId { get; set; }
        [Required]
        public int ItemId { get; set; }
        [Required]
        public String ImagePath { get; set; }
        public DateTime UploadedAt { get; set; }
        public Item Item { get; set; } = null!;
    }
}
