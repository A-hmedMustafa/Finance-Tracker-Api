using FinanceTracker.Api.Domain.Enums;

namespace FinanceTracker.Api.Domain
{
    public class Transaction
    {

        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public string OwnerUserId { get; set; } = default!;
    }


}
