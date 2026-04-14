using FinanceTracker.Api.Domain;

namespace FinanceTracker.Api.Contracts
{
    public record CreateTransactionRequest(decimal Amount, DateTime? Date,int Type, Guid CategoryId);
    public record GetTransactonResponse(Guid Id, decimal Amount, DateTime? Date, int Type, Guid CategoryId);
    public record CreateTransactionQuery(DateTime? From, DateTime? To, Guid? CategoryId,int? Type, int Page = 1, int PageSize = 20);

}
