using FinanceTracker.Api.Domain;

namespace FinanceTracker.Api.Infrastructure
{
    public interface IJwtTokenService
    {
        public string GenerateNewAccessToken(ApplicationUser user);
    }
}
