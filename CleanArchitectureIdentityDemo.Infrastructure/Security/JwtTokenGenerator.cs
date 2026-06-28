using CleanArchitectureIdentityDemo.Application.Security;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CleanArchitectureIdentityDemo.Infrastructure.Security
{
    public class JwtTokenGenerator(
        JwtSettings settings) : IJwtTokenGenerator
    {
        public string GenerateToken(string userId, string email)
        {
            // Creating the Signing Key

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Adding Claims

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email)
            };

            // Creating the JWT Token

            var token = new JwtSecurityToken(
                issuer: settings.Issuer,
                audience: settings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
                signingCredentials: creds
            );

            // Serializing the Token

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
