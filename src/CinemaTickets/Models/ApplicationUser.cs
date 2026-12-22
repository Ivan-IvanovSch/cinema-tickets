using Microsoft.AspNetCore.Identity;

namespace cinemaTickets.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
