using Microsoft.EntityFrameworkCore;
using TodoBackend.Models;

namespace TodoBackend.Data
{
    public class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
        {
        }

        public DbSet<Todo> Todos { get; set; } = null!;
        public DbSet<Subtask> Subtasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Todo entity
            modelBuilder.Entity<Todo>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Text)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.Property(t => t.Priority)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasDefaultValue("Medium");
                entity.Property(t => t.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(t => t.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Configure relationship with Subtasks
                entity.HasMany(t => t.Subtasks)
                    .WithOne(s => s.Todo)
                    .HasForeignKey(s => s.TodoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Subtask entity
            modelBuilder.Entity<Subtask>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Text)
                    .IsRequired()
                    .HasMaxLength(500);
                entity.Property(s => s.Complete)
                    .HasDefaultValue(false);
                entity.Property(s => s.Order)
                    .IsRequired();
                entity.Property(s => s.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(s => s.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Create index on TodoId for performance
                entity.HasIndex(s => s.TodoId);

                // Create composite index on TodoId and Order for ordering within a todo
                entity.HasIndex(s => new { s.TodoId, s.Order });
            });
        }
    }
}