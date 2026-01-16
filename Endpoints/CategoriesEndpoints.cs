using FinanceTracker.Api.Contracts;
using FinanceTracker.Api.Domain;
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
            // Example: GET /api/v1/categories/ --> Get all categories
            group.MapGet("/", async (AppDbContext db) =>{
                var cateforiesToReturn = await db.Categories.OrderBy(cat => cat.Name).Select(cat => new { cat.Id,cat.Name}).ToListAsync();

                return Results.Ok(cateforiesToReturn);
            });

            // 3) Define a GET endpoint to retrieve a specific category by its ID
            // Example: GET /api/v1/categories/{id} --> Get category by ID

            group.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
            {
                var categoryToReturn = await db.Categories.FirstOrDefaultAsync(cat => cat.Id == id);

                if (categoryToReturn == null)
                    return Results.NotFound(new { error = "Category Not Found" });

                return Results.Ok(new GetCategoryResponse(categoryToReturn.Id,categoryToReturn.Name));

            });

            // 4) Define a POST endpoint to create a new category 
            // Example: POST /api/v1/categories/ --> Create a new category  --> with category data in the request body

            group.MapPost("/", async (CreateCategoryRequest request, AppDbContext db) =>
            {
                var name = (request.Name ?? "").Trim();
                if (string.IsNullOrWhiteSpace(name))
                    return Results.BadRequest(new { error = "Name Is Required" });

                if(name.Length > 100) 
                    return Results.BadRequest(new { error = "Name Can Not Be Longer Than 100 Characters" });

                var newCategory = new Category
                {
                    Id = Guid.NewGuid(),
                    Name = name
                };

                db.Categories.Add(newCategory);
                await db.SaveChangesAsync();

                var response = new GetCategoryResponse(newCategory.Id, newCategory.Name);

                return Results.Created($"/api/v1/categories/{response.Id}", response);
               
            });

            return group;
        }
    }
}
