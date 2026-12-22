using System.Security.Claims;
using AracKiralama.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AracKiralama.Helpers
{
    public class AppClaimsFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName));
            identity.AddClaim(new Claim("PhotoUrl", user.PhotoUrl));
            return identity;
        }
    }
}
