using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
		modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");
		
        // 順便塞入兩筆初始種子資料 (Seed Data)，方便待會測試
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "餐飲", Type = "Expense" },
            new Category { Id = 2, Name = "交通", Type = "Expense" }
        );
    }
}
