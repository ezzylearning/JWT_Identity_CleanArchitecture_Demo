using CleanArchitectureIdentityDemo.Application.Security;

using Microsoft.AspNetCore.Identity;

namespace CleanArchitectureIdentityDemo.Infrastructure.Security
{
    public class AuthService(
        UserManager<IdentityUser> userManager,
        IJwtTokenGenerator jwtTokenGenerator) : IAuthService
    {
        public async Task<string> ValidateUserAsync(string email, string password)
        {
            // Find the user
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                throw new Exception("Invalid credentials.");
            }

            // Validate the password
            var isValidPassword = await userManager.CheckPasswordAsync(user, password);
            if (!isValidPassword)
            {
                throw new Exception("Invalid credentials.");
            }

            // Generate JWT Token
            return jwtTokenGenerator.GenerateToken(user.Id, email);
        }

        public async Task<string> RegisterUserAsync(string email, string password)
        {
            // Check Existing Users
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser is not null)
            {
                throw new Exception("User already exists.");
            }

            // Create Identity User
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
            };
                        
            // Persist User with Identity
            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new Exception(string.Join(",", result.Errors.Select(x => x.Description)));
            }

            // Issue JWT Token
            return jwtTokenGenerator.GenerateToken(user.Id, user.Email!);
        }
    }
}
