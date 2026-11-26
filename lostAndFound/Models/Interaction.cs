using System.ComponentModel.DataAnnotations;
namespace lostAndFound.Models

{
    public class Interaction
    {
        [Key]
        public int InteractionId { get; set; }
        public int ItemId { get; set; }
        public int UserId { get; set; }
        public string InteractionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
