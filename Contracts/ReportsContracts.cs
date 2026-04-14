namespace FinanceTracker.Api.Contracts
{
    public record MonthlySummeryResponse(int Year, int Month,decimal Income, decimal Outcome, decimal Net);

    public record CategorySummeryItem(Guid CategoryId, string CategoryName, decimal Total);
}
