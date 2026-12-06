using Microsoft.AspNetCore.Identity;

namespace CvBuilder.Infrastructure.Identity
{
    // Step 1: Extend ASP.NET Core IdentityUser with extra properties for our SaaS users.
    public class ApplicationUser : IdentityUser
    {
        // Full display name of the user
        public string FullName { get; set; } = string.Empty;

        // Determines Free (false) vs Premium (true) SaaS tier
        public bool IsPremium { get; set; } = false;

        // When the user registered
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
