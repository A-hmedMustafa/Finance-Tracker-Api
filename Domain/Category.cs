namespace FinanceTracker.Api.Domain
{
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string NormalizedName { get; set; } = default!;
        public string OwnerUserId { get; set; } = default!;
    }
}
