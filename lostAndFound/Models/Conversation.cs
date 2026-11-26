using System.ComponentModel.DataAnnotations;
namespace lostAndFound.Models
{
    public class Conversation
    {
        [Key]
        public int ConversationId { get; set; }
        public int ItemId { get; set; }
        public int InteractionId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
