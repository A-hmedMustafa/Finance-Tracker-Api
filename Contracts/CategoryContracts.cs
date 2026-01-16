namespace FinanceTracker.Api.Contracts
{
    public record CreateCategoryRequest(string Name);
    public record GetCategoryResponse (Guid Id, string Name);
}
