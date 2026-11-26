using System.ComponentModel.DataAnnotations;
namespace lostAndFound.Models
{
    public class Report
    {
        [Key]
        public int ReportId { get; set; }
        public int ItemId { get; set; }
        public int ReporterId { get; set; }
        public String Reason { get; set; }
        public String Description { get; set; }
        public String Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
