
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace lostAndFound.Models
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        [Required]
        public int ConversationId { get; set; }

        [Required]
        public string SenderId { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string MessageContent { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public Conversation Conversation { get; set; } = null!;

        public IdentityUser Sender { get; set; } = null!;
    }
}
