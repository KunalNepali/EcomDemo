// Models/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace EcommerceDemo.Models
{
    public class ApplicationUser : IdentityUser
    {
        // You can add custom properties here
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}