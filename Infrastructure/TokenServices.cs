using FinanceTracker.Api.Domain;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace FinanceTracker.Api.Infrastructure
{
    public static class TokenServices
    {
        public static string GenerateRefreshToken()
        {
            var tokenBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToBase64String(tokenBytes);
        }

        public static string HashRefreshToken(string token)
        {
            using var sha = SHA256.Create();

            var hashedToken = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
            
            return Convert.ToBase64String(hashedToken);
        }

        
    }
}
