using Microsoft.EntityFrameworkCore;
using ApiProject.Model;

namespace ApiProject.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1,
                Title = "C# Fundamentals",
                Fee = 99.99,
                StartingDate = new DateOnly(2026, 4, 1),
                SeatCapacity = 30
            },
            new Course
            {
                Id = 2,
                Title = "ASP.NET Core Web API",
                Fee = 149.99,
                StartingDate = new DateOnly(2026, 4, 15),
                SeatCapacity = 25
            },
            new Course
            {
                Id = 3,
                Title = "Entity Framework Core",
                Fee = 129.99,
                StartingDate = new DateOnly(2026, 5, 1),
                SeatCapacity = 20
            },
            new Course
            {
                Id = 4,
                Title = "SQL Server Basics",
                Fee = 89.99,
                StartingDate = new DateOnly(2026, 5, 15),
                SeatCapacity = 35
            },
            new Course
            {
                Id = 5,
                Title = "REST API Development",
                Fee = 159.99,
                StartingDate = new DateOnly(2026, 6, 1),
                SeatCapacity = 25
            });
    }
}