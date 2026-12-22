using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models;

public class Cinema : IEntity
{
    public int Id { get; set; }

    [Display(Name = "Cinema Logo")]
    [Required]
    public string Logo { get; set; } = string.Empty;

    [Display(Name = "Cinema Name")]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<Movie> Movies { get; set; } = [];
}
