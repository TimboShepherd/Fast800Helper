using Microsoft.EntityFrameworkCore;
using Fast800Helper.Core.Entities;

namespace Fast800Helper.Infrastructure.Data;

public class Fast800HelperDbContext : DbContext
{
    public Fast800HelperDbContext(DbContextOptions<Fast800HelperDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserAccount> UserAccounts { get; set; } = null!;
    public DbSet<AuthenticationToken> AuthenticationTokens { get; set; } = null!;
    public DbSet<DailyNutrition> DailyNutritions { get; set; } = null!;
    public DbSet<ShoppingListItem> ShoppingListItems { get; set; } = null!;
    public DbSet<MacroTarget> MacroTargets { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure UserAccount
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasOne<AuthenticationToken>()
                .WithMany()
                .HasForeignKey(e => e.AuthenticationTokenId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AuthenticationToken
        modelBuilder.Entity<AuthenticationToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AccessToken).IsRequired();
            entity.Property(e => e.RefreshToken);
        });

        // Configure DailyNutrition
        modelBuilder.Entity<DailyNutrition>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Calories).HasPrecision(10, 2);
            entity.Property(e => e.Protein).HasPrecision(10, 2);
            entity.Property(e => e.Carbohydrates).HasPrecision(10, 2);
            entity.Property(e => e.Fat).HasPrecision(10, 2);
            entity.Property(e => e.Fiber).HasPrecision(10, 2);
            entity.Property(e => e.RawJsonData).IsRequired();
            entity.HasOne(e => e.UserAccount)
                .WithMany()
                .HasForeignKey(e => e.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserAccountId, e.Date }).IsUnique();
        });

        // Configure ShoppingListItem
        modelBuilder.Entity<ShoppingListItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.EstimatedCalories).HasPrecision(10, 2);
            entity.Property(e => e.EstimatedProtein).HasPrecision(10, 2);
            entity.HasOne(e => e.UserAccount)
                .WithMany()
                .HasForeignKey(e => e.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure MacroTarget
        modelBuilder.Entity<MacroTarget>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DailyCalories).HasPrecision(10, 2);
            entity.Property(e => e.DailyProtein).HasPrecision(10, 2);
            entity.Property(e => e.DailyCarbohydrates).HasPrecision(10, 2);
            entity.Property(e => e.DailyFat).HasPrecision(10, 2);
            entity.HasOne(e => e.UserAccount)
                .WithMany()
                .HasForeignKey(e => e.UserAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
