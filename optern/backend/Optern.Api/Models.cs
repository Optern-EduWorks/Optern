using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Optern.Api;

public enum UserRole
{
    Student,
    Recruiter,
    InstitutionAdmin,
    SystemAdmin
}

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; } = UserRole.Student;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public bool IsVerified { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Opportunity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string[] Skills { get; set; } = Array.Empty<string>();

    [Required]
    public Guid PostedByUserId { get; set; }

    public DateTime PostedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ApplicationEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid OpportunityId { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public string Status { get; set; } = "Applied"; // Applied, Interview, Selected, Rejected, Completed

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class OpternDbContext : DbContext
{
    public OpternDbContext(DbContextOptions<OpternDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Opportunity>().Property(o => o.Skills).HasConversion(
            v => string.Join(',', v ?? Array.Empty<string>()),
            v => v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        );
    }
}