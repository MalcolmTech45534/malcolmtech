using Microsoft.EntityFrameworkCore;
using ShineCityCleaners.Models;

namespace ShineCityCleaners.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Job> Jobs { get; set; } = null!;
    public DbSet<Staff> Staffs { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
}
