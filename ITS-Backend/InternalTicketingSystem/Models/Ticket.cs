using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternalTicketingSystem.Models
{
    [Table("Ticket")]
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }

        // Foreign key to Creator
        public int CreatorId { get; set; }

        [ForeignKey("CreatorId")]
        public User Creator { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public string Priority { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        // Foreign key to User
        [ForeignKey("AssigneeId")]
        public int AssigneeId { get; set; }
        
        public User Assignee { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string TeamName { get; set; }
    }
}
