using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public abstract class PersonFormModel
{
    [Required, Display(Name = "Profile Picture")]
    public string ProfilePictureURL { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 3), Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, Display(Name = "Biography")]
    public string Bio { get; set; } = string.Empty;
}

public sealed class ActorFormModel : PersonFormModel { }
public sealed class ProducerFormModel : PersonFormModel { }
