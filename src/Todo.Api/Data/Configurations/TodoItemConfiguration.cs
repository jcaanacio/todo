using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Todo.Api.Data.Configurations;

public sealed class TodoItemConfiguration
    : IEntityTypeConfiguration<TodoItem>
{
    public void Configure(
        EntityTypeBuilder<TodoItem> builder)
    {
        builder.ToTable("Todos");

        builder.HasKey(todo => todo.Id);

        builder.Property(todo => todo.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(todo => todo.Description)
            .HasMaxLength(1000);

        builder.Property(todo => todo.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(todo => todo.Priority)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(todo => todo.DueDate)
            .HasColumnType("datetimeoffset");

        builder.Property(todo => todo.CreatedAt)
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(todo => todo.UpdatedAt)
            .HasColumnType("datetimeoffset")
            .IsRequired();

        builder.Property(todo => todo.CompletedAt)
            .HasColumnType("datetimeoffset");

        SeedData(builder);
    }

    private static void SeedData(
        EntityTypeBuilder<TodoItem> builder)
    {
        var firstCreatedAt = new DateTimeOffset(
            2026,
            7,
            19,
            12,
            0,
            0,
            TimeSpan.Zero);

        var secondCreatedAt = new DateTimeOffset(
            2026,
            7,
            20,
            12,
            0,
            0,
            TimeSpan.Zero);

        builder.HasData(
            new TodoItem
            {
                Id = Guid.Parse(
                    "4b11a74d-6f57-4d78-91fc-d1dfdcd7af01"),
                Title = "Learn ASP.NET Core",
                Description =
                    "Create a Todo API using services and repositories.",
                Status = TodoStatus.InProgress,
                Priority = TodoPriority.High,
                DueDate = firstCreatedAt.AddDays(3),
                CreatedAt = firstCreatedAt,
                UpdatedAt = firstCreatedAt,
                CompletedAt = null
            },
            new TodoItem
            {
                Id = Guid.Parse(
                    "4b11a74d-6f57-4d78-91fc-d1dfdcd7af02"),
                Title = "Set up MSSQL",
                Description =
                    "Run SQL Server using Docker Compose.",
                Status = TodoStatus.Pending,
                Priority = TodoPriority.Medium,
                DueDate = secondCreatedAt.AddDays(5),
                CreatedAt = secondCreatedAt,
                UpdatedAt = secondCreatedAt,
                CompletedAt = null
            });
    }
}