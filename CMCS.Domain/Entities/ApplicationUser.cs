using Microsoft.AspNetCore.Identity;

namespace CMCS.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ICollection<Claim>? Claims { get; set; }
}
