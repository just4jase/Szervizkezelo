using Microsoft.AspNetCore.Identity;

namespace ServiceDesk.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
}
