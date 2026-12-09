using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models
{
    public class ApplicationUser:IdentityUser
    {
        [Display(Name = "Full name")]
        public string FullName { get; set; }
    }
}
