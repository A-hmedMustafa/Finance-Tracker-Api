using FinanceTracker.Api.Domain;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinanceTracker.Api.Infrastructure
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string GenerateNewAccessToken(ApplicationUser user)
        {
            var JwtSection = configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSection["Secret"]));
            var issuer = JwtSection["Issuer"];
            var audience = JwtSection["Audience"];
            var expiry = int.TryParse(JwtSection["ExpiryMinutes"],out var mins) ? mins : 10;

            if (key is null)
                throw new InvalidOperationException("Missing Secret Key");
            var signingCredintials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var userClaims = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, user.Id),

                new (ClaimTypes.Name, user.UserName ?? "")
            };

            if (!string.IsNullOrWhiteSpace(user.Email))
                userClaims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));

            var jwtToken = new JwtSecurityToken
                (issuer:issuer,
                audience:audience,
                claims:userClaims,
                expires:DateTime.UtcNow.AddMinutes(expiry),
                signingCredentials:signingCredintials
                );

            var stringToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            return stringToken;
        }
    }
}
