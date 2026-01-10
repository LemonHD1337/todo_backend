using Microsoft.EntityFrameworkCore;
using Todo.Api.Domain.Entities;
using Todo.Api.Domain.Enums;

namespace Todo.Api.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<TodoTask> Tasks { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<TaskComment> Comments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Color)
                .HasMaxLength(20);
        });

        modelBuilder.Entity<TodoTask>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Description)
                .HasMaxLength(1000);
            
            entity.OwnsOne(e => e.PriorityScore, priority =>
            {
                priority.Property(p => p.Value)
                    .HasColumnName("Priority")
                    .IsRequired();
            });

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<int>();

            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaskComment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Author)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Message)
                .IsRequired()
                .HasMaxLength(1000);

            entity.HasOne(e => e.Task)
                .WithMany()
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public async Task SeedDataAsync()
    {
        if (!await Categories.AnyAsync())
        {
            var workCategory = new Category("Work", "#FF5733");
            var homeCategory = new Category("Home", "#33C1FF");

            await Categories.AddRangeAsync(workCategory, homeCategory);
            await SaveChangesAsync();

            var task1 = new TodoTask(
                "Complete project documentation",
                "Write comprehensive documentation for the Todo API project",
                workCategory.Id,
                Priority.High,
                DateTime.UtcNow.AddDays(7)
            );

            var task2 = new TodoTask(
                "Buy groceries",
                "Milk, eggs, bread, and vegetables",
                homeCategory.Id,
                Priority.Medium,
                DateTime.UtcNow.AddDays(1)
            );

            await Tasks.AddRangeAsync(task1, task2);
            await SaveChangesAsync();
        }
    }
}

