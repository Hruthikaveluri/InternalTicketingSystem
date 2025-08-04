using InternalTicketingSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Teams
{
    [Key]
    public int TeamId { get; set; }

    [Required]
    [MaxLength(100)]
    public string TeamName { get; set; }

    public ICollection<User> Users { get; set; }
}
