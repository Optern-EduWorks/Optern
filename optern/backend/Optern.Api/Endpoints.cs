using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Optern.Api;

public static class EndpointRegistration
{
    public static void AddOpternServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OpternDbContext>(options =>
        {
            options.UseSqlite(configuration.GetConnectionString("Default"));
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

        services.AddAuthorization();
    }

    public static void MapOpternEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/register", async (OpternDbContext db, IConfiguration cfg, RegisterRequest req) =>
        {
            if (await db.Users.AnyAsync(u => u.Email == req.Email))
            {
                return Results.BadRequest(new { error = "Email already exists" });
            }

            var user = new User
            {
                Email = req.Email.Trim().ToLowerInvariant(),
                FirstName = req.FirstName,
                LastName = req.LastName,
                Role = req.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Ok(new { id = user.Id });
        }).WithOpenApi();

        app.MapPost("/auth/login", async (OpternDbContext db, IConfiguration cfg, LoginRequest req) =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            {
                return Results.Unauthorized();
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!);
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(int.Parse(cfg["Jwt:ExpiresMinutes"] ?? "120")),
                Issuer = cfg["Jwt:Issuer"],
                Audience = cfg["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            return Results.Ok(new { token = jwt });
        }).WithOpenApi();

        app.MapGet("/opportunities", async (OpternDbContext db) =>
        {
            var items = await db.Opportunities
                .OrderByDescending(o => o.PostedAtUtc)
                .Take(50)
                .ToListAsync();
            return Results.Ok(items);
        }).WithOpenApi();

        app.MapPost("/opportunities", async (OpternDbContext db, CreateOpportunityRequest req) =>
        {
            var item = new Opportunity
            {
                Title = req.Title,
                Description = req.Description,
                Skills = req.Skills ?? Array.Empty<string>(),
                PostedByUserId = req.PostedByUserId
            };
            db.Opportunities.Add(item);
            await db.SaveChangesAsync();
            return Results.Ok(item);
        }).WithOpenApi();

        app.MapPost("/applications", async (OpternDbContext db, CreateApplicationRequest req) =>
        {
            var application = new ApplicationEntity
            {
                OpportunityId = req.OpportunityId,
                UserId = req.UserId,
                Status = "Applied"
            };
            db.Applications.Add(application);
            await db.SaveChangesAsync();
            return Results.Ok(application);
        }).WithOpenApi();

        app.MapGet("/applications/by-user/{userId:guid}", async (OpternDbContext db, Guid userId) =>
        {
            var items = await db.Applications.Where(a => a.UserId == userId).ToListAsync();
            return Results.Ok(items);
        }).WithOpenApi();
    }
}

public record RegisterRequest(string Email, string Password, string FirstName, string LastName, UserRole Role);
public record LoginRequest(string Email, string Password);
public record CreateOpportunityRequest(string Title, string Description, string[]? Skills, Guid PostedByUserId);
public record CreateApplicationRequest(Guid OpportunityId, Guid UserId);