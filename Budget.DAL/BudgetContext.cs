using Budget.DAL.Models;
using Budget.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Budget.DAL;
public class BudgetContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<MonthlyBudget> MonthlyBudgets { get; set; }
    public DbSet<SavingsTarget> SavingsTargets { get; set; }
    public BudgetContext(DbContextOptions<BudgetContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Transaction>()
            .Property(t => t.Type)
            .HasConversion<string>();

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.User)
            .WithMany(u => u.Transactions)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Category>()
            .HasOne(c => c.User)
            .WithMany(u => u.Categories)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MonthlyBudget>()
            .HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<MonthlyBudget>()
            .HasOne(b => b.User)
            .WithMany(u => u.MonthlyBudgets)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<SavingsTarget>()
            .HasOne(t => t.User)
            .WithMany(u => u.SavingsTargets)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<SavingsTarget>()
            .HasCheckConstraint("CK_SavingsTarget_TargetAmount", "TargetAmount >= 0");

        modelBuilder.Entity<SavingsTarget>()
            .HasCheckConstraint("CK_SavingsTarget_CurrentAmount", "CurrentAmount >= 0");

        modelBuilder.Entity<MonthlyBudget>()
            .HasCheckConstraint("CK_MonthlyBudget_Amount", "Amount >= 0");

        modelBuilder.Entity<MonthlyBudget>()
            .HasCheckConstraint("CK_MonthlyBudget_Month", "Month >= 1 AND Month <= 12");

        modelBuilder.Entity<MonthlyBudget>()
            .HasCheckConstraint("CK_MonthlyBudget_Year", "Year >= 0");
    }
}
