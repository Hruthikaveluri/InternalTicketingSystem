using InternalTicketingSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace InternalTicketingSystem.DTOs.Ticket
{
    public class TicketDTO
    {
        public int? TicketId { get; set; }
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Status { get; set; }
        [Required]
        public string Priority { get; set; }
        [Required]
        public DateTime CreatedDate { get; set; }

        public string Creator {  get; set; }
        public string Assignee { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public string TeamName { get; set; }
       
    }
}
