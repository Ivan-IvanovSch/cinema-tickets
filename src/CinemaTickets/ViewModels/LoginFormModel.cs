using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.ViewModels;

public sealed class LoginFormModel
{
    [Required]
    public string UserName { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}
