using FinanceTracker.Api.Contracts;
using FinanceTracker.Api.Domain;
using FinanceTracker.Api.Infrastructure;
using FinanceTracker.Api.Migrations;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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
            group.MapGet("/", async (HttpContext httpContext ,AppDbContext db) =>{
                var currentUserId = GetUserId(httpContext);
                if(string.IsNullOrWhiteSpace(currentUserId))
                    return ApiErrors.Unauthorized();

                var cateforiesToReturn = await db.Categories
                .Where(c=>c.OwnerUserId == currentUserId)
                .OrderBy(cat => cat.Name)
                .Select(cat => new GetCategoryResponse(cat.Id,cat.Name))
                .ToListAsync();

                return Results.Ok(cateforiesToReturn);
            }).RequireAuthorization();



            // 3) Define a GET endpoint to retrieve a specific category by its ID
            // Example: GET /api/v1/categories/{id} --> Get category by ID
            group.MapGet("/{id:guid}", async (Guid id, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);

                if (string.IsNullOrWhiteSpace(currentUserId))
                    return ApiErrors.Unauthorized();

                var categoryToReturn = await db.Categories
                .Where(cat => cat.Id == id && cat.OwnerUserId == currentUserId)
                .Select(cat=> new GetCategoryResponse(cat.Id,cat.Name))
                .FirstOrDefaultAsync();

                if (categoryToReturn == null)
                    return ApiErrors.NotFound("Category Not Found");

                return Results.Ok(new GetCategoryResponse(categoryToReturn.Id,categoryToReturn.Name));

            }).RequireAuthorization();



            // 4) Define a POST endpoint to create a new category 
            // Example: POST /api/v1/categories/ --> Create a new category  --> with category data in the request body
            group.MapPost("/", async (CreateCategoryRequest request, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);

                if (string.IsNullOrWhiteSpace(currentUserId))
                    return ApiErrors.Unauthorized();

                var name = (request.Name ?? "").Trim();
                if (string.IsNullOrWhiteSpace(name))
                    return ApiErrors.Validation("Name Is Required"); 



                if(name.Length > 100) 
                    return ApiErrors.Validation("Name Can Not Be Longer Than 100 Characters");



                var normalizedName = name.ToUpperInvariant();
                var categoryExists = await db.Categories.AnyAsync(cat => cat.NormalizedName == normalizedName && cat.OwnerUserId == currentUserId);

                if (categoryExists)
                    return ApiErrors.Conflict("Category Already Exists");


                var newCategory = new Category
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    NormalizedName = normalizedName,
                    OwnerUserId = currentUserId
                };

                db.Categories.Add(newCategory);
                try
                {
                    await db.SaveChangesAsync();
                }catch(DbUpdateException)
                {
                    return ApiErrors.Conflict("Category Already Exists");
                }
                //var response = new GetCategoryResponse(newCategory.Id, newCategory.Name);

                //return Results.Created($"/api/v1/categories/{response.Id}", response);
                return Results.Created($"/api/v1/categories/{newCategory.Id}", new GetCategoryResponse(newCategory.Id,newCategory.Name));

            }).RequireAuthorization();




            // 5) Define a PUT endpoint to update an existing category by its ID
            // Example: PUT /api/v1/categories/{id} --> Update category by ID --> with updated category data in the request body
            group.MapPut("/{id:guid}", async (Guid id , CreateCategoryRequest requset, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);
                if (string.IsNullOrWhiteSpace(currentUserId))
                    return ApiErrors.Unauthorized();
                var categoryToUpdate = await db.Categories.FirstOrDefaultAsync(cat => cat.Id == id && cat.OwnerUserId == currentUserId);

                if(categoryToUpdate == null)
                    return ApiErrors.NotFound("Category Not Found");


                var name = (requset.Name ?? "").Trim();


                if (string.IsNullOrWhiteSpace(name))
                    return ApiErrors.Validation("Name Is Required");


                if(name.Length > 100)
                    return ApiErrors.Validation("Name Can Not Be Longer Than 100 Characters");

    
                var normalized = name.ToUpperInvariant();
                // If the normalized name is changing, ensure it doesn't conflict with another record
                if (categoryToUpdate.NormalizedName != normalized)
                {
                    var exists = await db.Categories.AnyAsync(c => c.NormalizedName == normalized && c.Id != id && c.OwnerUserId == currentUserId);
                    if (exists)
                        return Results.Conflict(new { error = "Category name already exists." });
                }

                categoryToUpdate.Name = name;
                categoryToUpdate.NormalizedName = normalized;


                try
                {
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    return ApiErrors.Conflict("Failed To Update Category Name");
                }


                return Results.Ok(new GetCategoryResponse(categoryToUpdate.Id,categoryToUpdate.Name));

            }).RequireAuthorization();




            // 6) Define a DELETE endpoint to delete a category by its ID
            // Example: DELETE /api/v1/categories/{id} --> Delete category by ID
            group.MapDelete("/{id:guid}", async (Guid id, HttpContext httpContext, AppDbContext db) =>
            {
                var currentUserId = GetUserId(httpContext);

                if (string.IsNullOrWhiteSpace(currentUserId))
                    return ApiErrors.Unauthorized();


                var categoryToDelete =  await db.Categories.FirstOrDefaultAsync(cat => cat.Id == id && cat.OwnerUserId == currentUserId);
                if(categoryToDelete == null)
                    return ApiErrors.NotFound("Category Not Found");

                    db.Categories.Remove(categoryToDelete);
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    return ApiErrors.Conflict("Failed To Delete Category");
                }
                return Results.NoContent();
            }).RequireAuthorization();
            return group;
        }

        static string? GetUserId(HttpContext httpContext) => httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
