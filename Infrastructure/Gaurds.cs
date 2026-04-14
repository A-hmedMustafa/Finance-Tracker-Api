namespace FinanceTracker.Api.Infrastructure
{
    public static class Gaurds
    {
        public static bool IsValidAmount(decimal amount) => amount > 0;
        public static bool IsValidMonth(int month) => month is >= 1 and <= 12;
        public static bool IsValidDateRange(DateTime? from, DateTime? to) => !(from.HasValue && to.HasValue && from > to);
    }
}
