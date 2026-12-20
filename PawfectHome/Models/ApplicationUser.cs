using Microsoft.AspNetCore.Identity;

namespace PawfectHome.Models;

// IdentityUser already contains Email, PasswordHash, security stamps, etc.
// Keeping our own class makes it easy to add profile fields later.
public class ApplicationUser : IdentityUser
{
    public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
}
