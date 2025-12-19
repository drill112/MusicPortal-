using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MusicPortal.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "Approved")]
        public bool IsApproved { get; set; } = false;
    }
}
