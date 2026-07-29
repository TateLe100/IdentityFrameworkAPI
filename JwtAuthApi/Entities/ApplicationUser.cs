using Microsoft.AspNetCore.Identity;

namespace JwtAuthApi.Entities;

public class ApplicationUser : IdentityUser
{
    public string FName { get; set; }
    public string LName { get; set; }
}