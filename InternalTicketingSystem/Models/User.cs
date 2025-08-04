using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InternalTicketingSystem.Models
{
    [Table("UserDetails")]
    [Index(nameof(Email), IsUnique = true)] // unique email at DB level
    [Index(nameof(Name), IsUnique = true)]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; }

        public int TeamId { get; set; }
        public Teams Team { get; set; }

        public ICollection<Ticket>? Tickets { get; set; }
        
    }
}
