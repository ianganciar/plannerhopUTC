using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlannerParaLideres.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PlannerParaLideres.Infrastructure.Auth
{
    public class JwtTokenGenerator(IConfiguration configuration) : IJwtTokenGenerator
    {
        private readonly string _jwtSecret = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Secret not found in configuration.");
       

        public string GenerateToken(AppUser user, IList<string> roles)
        {
            var userName = user.UserName ?? throw new ArgumentException("UserName cannot be null");
            var firstName = user.FirstName ?? "Unknown";

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.GivenName, firstName)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
