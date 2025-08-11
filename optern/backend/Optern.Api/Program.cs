using Serilog;
using Optern.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithOrigins("http://localhost:4200"));
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpternServices(builder.Configuration);

var app = builder.Build();

// DB init/seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OpternDbContext>();
    db.Database.EnsureCreated();
    if (!await db.Opportunities.AnyAsync())
    {
        db.Opportunities.AddRange(
            new Opportunity
            {
                Title = "Frontend Intern",
                Description = "Work on Angular 17 and Tailwind UI components.",
                Skills = new[] { "Angular", "Tailwind", "RxJS" },
                PostedByUserId = Guid.Empty
            },
            new Opportunity
            {
                Title = "Data Analyst Intern",
                Description = "Assist with SQL and dashboards.",
                Skills = new[] { "SQL", "Excel", "PowerBI" },
                PostedByUserId = Guid.Empty
            }
        );
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "optern-api" }))
   .WithName("Health")
   .WithOpenApi();

app.MapOpternEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
