using FinanceTracker.Api.Contracts;
using FinanceTracker.Api.Domain.Enums;
using FinanceTracker.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinanceTracker.Api.Endpoints
{
    public static class ReportsEndpoints
    {
        public static RouteGroupBuilder MapReportsEndpoints(this IEndpointRouteBuilder builder)
        {
            static string? GetUserId(HttpContext httpContext) => httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var group = builder.MapGroup("/api/v1/reports");

            group.Map("/monthly-summery", async (int year, int month, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);
                if (currentUserId is null) 
                    return ApiErrors.Unauthorized();

                if(month <1 || month > 12)
                    return ApiErrors.Validation("Invalid Month Number");

                var from = new DateTime(year, month, 1);
                var to = from.AddMonths(1);

                var transactions = db.Transactions.Where(t=>t.OwnerUserId == currentUserId && t.Date >= from && t.Date<to);

                var TotalIncome = await transactions.Where(t => t.Type == TransactionType.Income).SumAsync(t => t.Amount);

                var TotalExpense = await transactions.Where(t=>t.Type == TransactionType.Expense).SumAsync(t => t.Amount);


                return Results.Ok(new MonthlySummeryResponse(year,month,TotalIncome,TotalExpense,TotalIncome - TotalExpense));
            }).RequireAuthorization();

            group.Map("category-summery", async (int year, int month, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);
                if (currentUserId is null)
                    return ApiErrors.Unauthorized();

                if (!Gaurds.IsValidMonth(month))
                    return ApiErrors.Validation("Month must be between 1 and 12.");

                var from = new DateTime(year, month, 1);
                var to = from.AddMonths(1);

                var grouped = await db.Transactions
                  .Where(t =>
                      t.OwnerUserId == currentUserId &&
                      t.Type == TransactionType.Expense &&
                      t.Date >= from &&
                      t.Date < to)
                  .GroupBy(t => t.CategoryId)
                  .Select(g => new
                  {
                      CategoryId = g.Key,
                      Total = g.Sum(x => x.Amount)
                  })
                  .ToListAsync();

                var data = await db.Categories
                    .Where(c => c.OwnerUserId == currentUserId)
                    .Join(
                        grouped,
                        c => c.Id,
                        g => g.CategoryId,
                        (c, g) => new CategorySummeryItem(c.Id, c.Name, g.Total)
                    )
                    .OrderByDescending(x => x.Total)
                    .ToListAsync();


                return Results.Ok(data);
            });
            return group;
        }


    }
}
