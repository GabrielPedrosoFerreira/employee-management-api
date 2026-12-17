using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.DataContext;

/// <summary>
/// Application database context. Manages the SQL Server connection
/// and exposes the DbSets used by Entity Framework Core.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Initializes the context with the options provided by dependency injection.
    /// </summary>
    /// <param name="options">DbContext options, including the connection string.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Employees table.
    /// </summary>
    public DbSet<Employee> Employees { get; set; }
}
