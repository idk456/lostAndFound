using System.ComponentModel.DataAnnotations;
namespace lostAndFound.Models
{
    public class ConversationParticipant
    {
        [Key]
        public int ConversationParticipantId { get; set; }
        public int ConversationId { get; set; }
        public int UserId { get; set; }
    }
    }
