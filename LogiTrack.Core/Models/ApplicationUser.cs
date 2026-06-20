using Microsoft.AspNetCore.Identity;

namespace LogiTrack.Core.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
