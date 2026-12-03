using Microsoft.AspNetCore.Identity;

namespace Nexviron.Infrastructure.Identity;

public class AppRole : IdentityRole
{
    public int TenantId { get; set; }
}