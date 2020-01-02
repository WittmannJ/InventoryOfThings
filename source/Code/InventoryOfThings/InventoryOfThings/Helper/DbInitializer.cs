using InventoryOfThings.Data.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Helper
{
    public class DbInitializer
    {
        public static async Task Initialize (InventoryOfThingsContext context,
            UserManager<IdentityUser> userManager, 
            ILogger<DbInitializer> logger)
        {
            var users = userManager.Users.Count();
            if(users == 0) {
                var success = await CreateDefaultUser(userManager, logger, "admin@iotlab.com", "admin@iotlab.com");
                await SetPasswordForUser(userManager, logger, "admin@iotlab.com", success, "Test123!");
            }            
        }        

        private static async Task<IdentityUser> CreateDefaultUser(UserManager<IdentityUser> userManager, ILogger<DbInitializer> logger, string displayName, string email)
        {
            logger.LogInformation($"Create default user with email `{email}` for application");

            IdentityUser user = new IdentityUser
            {
                NormalizedUserName = displayName,
                Email = email,
                UserName = email
            };

            IdentityResult identityResult = await userManager.CreateAsync(user);

            if (identityResult.Succeeded)
            {
                logger.LogDebug($"Created default user `{email}` successfully");
            }
            else
            {
                ApplicationException exception = new ApplicationException($"Default user `{email}` cannot be created");
                //logger.LogError(exception, GetIdentiryErrorsInCommaSeperatedList(identityResult));
                throw exception;
            }

            IdentityUser createdUser = await userManager.FindByEmailAsync(email);
            return createdUser;
        }

        private static async Task SetPasswordForUser(UserManager<IdentityUser> userManager, ILogger<DbInitializer> logger, string email, IdentityUser user, string password)
        {
            logger.LogInformation($"Set password for default user `{email}`");
            IdentityResult identityResult = await userManager.AddPasswordAsync(user, password);
            if (identityResult.Succeeded)
            {
                logger.LogTrace($"Set password for default user `{email}` successfully");
            }
            else
            {
                ApplicationException exception = new ApplicationException($"Password for the user `{email}` cannot be set");
                //logger.LogError(exception, GetIdentiryErrorsInCommaSeperatedList(identityResult));
                throw exception;
            }
        }
    }
}
