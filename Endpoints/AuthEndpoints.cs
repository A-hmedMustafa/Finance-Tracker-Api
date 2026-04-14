using FinanceTracker.Api.Contracts;
using FinanceTracker.Api.Domain;
using FinanceTracker.Api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinanceTracker.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder builder)
        {
            // 1) Set "/api/v1/Auth" as the base route for all Auth endpoints
            var group = builder.MapGroup("/api/v1/Auth");

            // 2) Define a POST endpoint for user register
            // Example: POST /api/v1/Auth/register --> User register endpoint
            group.MapPost("/register", async (RegisterRequest request, UserManager<ApplicationUser> userManager) =>
            {
                var email = (request.Email ?? "").Trim();
                var password = (request.Password ?? "").Trim();


                if(string.IsNullOrWhiteSpace(email))
                    return ApiErrors.Validation("Email is required.");


                if(string.IsNullOrWhiteSpace(password))
                    return ApiErrors.Validation("Password is required.");


                var newUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email
                };


                var registerResult = await userManager.CreateAsync(newUser, password);
                if (!registerResult.Succeeded)
                {
                    var errors = registerResult.Errors.Select(e => e.Description).ToList();
                    return Results.BadRequest(new { errors });
                }


                return Results.Ok(new { message = "User registered successfully." });

            });


            // 3) Define a POST endpoint for user login
            // Example: POST /api/v1/Auth/login --> User login endpoint
            group.MapPost("/login", async (LoginRequest request, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration config, AppDbContext db, IJwtTokenService tokenService) =>
            {
                var email = (request.Email ?? "").Trim();
                var password = request.Password ?? "";

                var userToLogin = await userManager.FindByEmailAsync(email);
                if (userToLogin == null)
                    return ApiErrors.Validation("Invalid email or password.");

                var loginResult = await signInManager.CheckPasswordSignInAsync(userToLogin, password, false);
                   if (!loginResult.Succeeded)
                    return ApiErrors.Unauthorized();

                var accessToken = tokenService.GenerateNewAccessToken(userToLogin);
                
                var refreshToken = TokenServices.GenerateRefreshToken();
                var hashedRefreshToken = TokenServices.HashRefreshToken(refreshToken);

                db.RefreshTokens.Add(new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    TokenHash = hashedRefreshToken,
                    CreatedAtUtc = DateTime.UtcNow,
                    OwnerUserId = userToLogin.Id,
                    ExpiresAtUtc = DateTime.UtcNow.AddDays(14),
                });

                await db.SaveChangesAsync();

                return Results.Ok(new AuthResponse(accessToken, refreshToken));

            });


            // 4) Define a POST endpoint for refresh tokens
            // Example: POST /api/v1/Auth/refresh --> User Refesh The Current RefreshToken
            group.MapPost("/refresh", async (RefreshRequest request,UserManager<ApplicationUser> userManager, AppDbContext db, IJwtTokenService tokenService) =>
            {
                if (request.RefreshToken is null)
                    return ApiErrors.Validation("Refresh Token Is Required");
                var hashedRefreshToken = TokenServices.HashRefreshToken(request.RefreshToken);

                var tokenExists = await db.RefreshTokens.FirstOrDefaultAsync(re=>re.TokenHash == hashedRefreshToken);

                if (tokenExists is null)
                    return ApiErrors.Unauthorized();

                if(tokenExists.RevokedAtUtc is not null)
                    return ApiErrors.Unauthorized();

                if(tokenExists.ExpiresAtUtc <= DateTime.UtcNow)
                    return ApiErrors.Unauthorized();

                var newRefreshToken = TokenServices.GenerateRefreshToken();
                var hashed = TokenServices.HashRefreshToken(newRefreshToken);

                var currentUser = await userManager.FindByIdAsync(tokenExists.OwnerUserId);
                if (currentUser is null)
                    return ApiErrors.Unauthorized();

                var newRefresh = new RefreshToken
                {
                    Id = Guid.NewGuid(),
                    OwnerUserId = currentUser.Id,
                    CreatedAtUtc = DateTime.UtcNow,
                    ExpiresAtUtc = DateTime.UtcNow.AddDays(14),
                    TokenHash = hashed
                };

                tokenExists.ExpiresAtUtc = DateTime.UtcNow;
                tokenExists.ReplacedByTokenId = newRefresh.Id;

                db.RefreshTokens.Add(newRefresh);
                await db.SaveChangesAsync();
                var accessToken = tokenService.GenerateNewAccessToken(currentUser);
                return Results.Ok(new AuthResponse(accessToken, newRefreshToken));

            });

            // 5) Define a POST endpoint for Logout
            // Example: POST /api/v1/Auth/logout --> User Logs out
            group.MapPost("/logout", async (UserManager<ApplicationUser> userManager, LogoutRequest request, AppDbContext db) =>
            {
                if(request.RefreshToken is null )
                    return ApiErrors.Unauthorized();

                var hashed = TokenServices.HashRefreshToken(request.RefreshToken);

                var tokenExists = db.RefreshTokens.FirstOrDefault(re=>re.TokenHash == hashed);

                if(tokenExists is null) return ApiErrors.Unauthorized();
            
                if(tokenExists.ExpiresAtUtc <  DateTime.UtcNow)
                    return ApiErrors.Unauthorized();
                if(tokenExists.RevokedAtUtc is null)
                {
                    tokenExists.RevokedAtUtc = DateTime.UtcNow;
                    await db.SaveChangesAsync();
                    return Results.Ok("Signed out successfully");                   
                }
            
                return Results.NoContent();
                
            });

            return group;
        }

    }
}
