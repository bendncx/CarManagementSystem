using CarManagementSystem.Data;
using Microsoft.AspNetCore.Identity;

namespace CarManagementSystem.Components.Account
{
    internal sealed class IdentityUserAccessor(UserManager<CarManagementSystemUser> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<CarManagementSystemUser> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/InvalidUser", $"Error: Unable to load user with ID '{userManager.GetUserId(context.User)}'.", context);
            }

            return user;
        }
    }
}
