using FinanceTracker.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Endpoints
{
    public static class CategoriesEndpoints
    {
        public static RouteGroupBuilder MapCategoriesEndpoints(this IEndpointRouteBuilder app)
        {
            // 1) Set "/api/v1/categories" as the base route for all category endpoints
            var group = app.MapGroup("/api/v1/categories");

            // 2) Define a GET endpoint to retrieve all categories, can be called by adding just "/" after the base route
            group.MapGet("/", async (AppDbContext db) =>{
                var cateforiesToReturn = await db.Categories.OrderBy(cat => cat.Name).Select(cat => new { cat.Id,cat.Name}).ToListAsync();

                return Results.Ok(cateforiesToReturn);
            });


            return group;
        }
    }
}
