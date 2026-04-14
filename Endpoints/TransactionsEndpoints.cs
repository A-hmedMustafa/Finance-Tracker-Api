using FinanceTracker.Api.Contracts;
using FinanceTracker.Api.Domain;
using FinanceTracker.Api.Domain.Enums;
using FinanceTracker.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinanceTracker.Api.Endpoints
{
    public static class TransactionsEndpoints
    {
        public static RouteGroupBuilder MapTransactionsEndpoints(this IEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup("/api/v1/transactions");

            group.MapPost("/new-transaction", async (CreateTransactionRequest request, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);

                if(currentUserId is null)
                    return ApiErrors.Unauthorized();


                if(!Gaurds.IsValidAmount(request.Amount))
                    return ApiErrors.Validation("Amount must be greater than zero.");

                if(!Enum.IsDefined(typeof(TransactionType), request.Type))
                    return ApiErrors.Validation("Invalid Transaction Type!");

                var categoryExists = await db.Categories.AnyAsync(cat => cat.Id == request.CategoryId && cat.OwnerUserId == currentUserId);

                if(!categoryExists)
                    return ApiErrors.NotFound("Category Not Found");

                var newTransaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = request.Amount,
                    Date = request.Date ?? DateTime.UtcNow,
                    OwnerUserId = currentUserId,
                    Type = (TransactionType)request.Type,
                    CategoryId = request.CategoryId
                };

                db.Transactions.Add(newTransaction);
                await db.SaveChangesAsync();

                return Results.Created($"/api/v1/transaction/{newTransaction.Id}",
                    new GetTransactonResponse(newTransaction.Id,newTransaction.Amount,newTransaction.Date,(int)newTransaction.Type,newTransaction.CategoryId));
            }).RequireAuthorization();

            group.MapGet("/category-summary", async (int year,int month, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);
                if(currentUserId == null)
                   return ApiErrors.Unauthorized();

                if (!Gaurds.IsValidMonth(month))
                    return ApiErrors.Validation("Month must be between 1 and 12.");

                var from = new DateTime(year, month, 1);
                var to = from.AddMonths(1);

                var transactions = await db.Transactions
                .Where(t => t.OwnerUserId == currentUserId
                && t.Type == TransactionType.Expense
                && t.Date >= from
                && t.Date < to).GroupBy(t => t.CategoryId).Select(group => new
                {
                    CategoryId = group.Key,
                    TotalAmount = group.Sum(t => t.Amount)
                }).ToListAsync();

                var categoryIdNameDictionary = await db.Categories
                .Where(c => c.OwnerUserId == currentUserId)
                .ToDictionaryAsync(c => c.Id, c => c.Name);

                var returnResult = transactions.Select(t => new
                {
                    CategoryId = t.CategoryId,
                    CategoryName = categoryIdNameDictionary.TryGetValue(t.CategoryId, out var name) ? name : "UNKNOWN",
                    Total = t.TotalAmount
                    
                }).OrderByDescending(t=>t.Total).ToList();
              
               return Results.Ok(returnResult);
            }).RequireAuthorization();

            static string? GetUserId(HttpContext httpContext) => httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return group;
        }
    }
}
