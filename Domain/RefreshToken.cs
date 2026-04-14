namespace FinanceTracker.Api.Domain
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string TokenHash { get; set; } = default!;   // store hash, not raw token
        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
        public Guid? ReplacedByTokenId { get; set; }        // for rotation chain
        public string OwnerUserId { get; set; } = default!;

    }
}
