using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models;

public abstract class Person : IEntity
{
    public int Id { get; set; }

    [Display(Name = "Profile Picture")]
    [Required]
    public string ProfilePictureURL { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Biography")]
    [Required]
    public string Bio { get; set; } = string.Empty;
}
