using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public sealed class CinemaFormModel
{
    [Required, Display(Name = "Cinema Logo")]
    public string Logo { get; set; } = string.Empty;

    [Required, Display(Name = "Cinema Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}
