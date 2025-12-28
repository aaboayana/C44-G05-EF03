using Inheritance.Models;
using Microsoft.EntityFrameworkCore;

namespace Inheritance.Context;

public class MyCompanyDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=MyCompanyEmployee;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // modelBuilder.Entity<FullTimeEmployee>()
        //     .HasBaseType(typeof(Employee)).HasDiscriminator<string>("FTEmployee");
        //
        // modelBuilder.Entity<PartTimeEmployee>()
        //     .HasBaseType(typeof(Employee)).HasDiscriminator<string>("PTEmployee");

        // modelBuilder.Entity<Employee>().HasDiscriminator<int>("EmployeeType")
        //     .HasValue<FullTimeEmployee>(1)
        //     .HasValue<PartTimeEmployee>(2)
        //     .HasValue<Employee>(0);

        // modelBuilder.Entity<Employee>().HasDiscriminator<string>("EmployeeType")
        //     .HasValue<FullTimeEmployee>("FTEmployee")
        //     .HasValue<PartTimeEmployee>("PTEmployee");

        modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployee");
        modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployee");
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }
    public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }
}