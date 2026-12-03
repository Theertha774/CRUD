using Microsoft.EntityFrameworkCore;
using CRUD.Models;
using System.ComponentModel;
using SQLitePCL;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Category>Category{get;set;}
    public DbSet<Product>Product{get;set;}
    public DbSet<blah>blah{get;set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                Id=1,
                Name="theertha",
                Age=21,
                Mark=50
            },
            new Student
            {
                Id=2,
                Name="Anamika",
                Age=22,
                Mark=45
            },
            new Student
            {
                Id=3,
                Name="sreya",
                Age=18,
                Mark=48
            },
            new Student
            {
                Id=4,
                Name="miya",
                Age=25,
                Mark=50
            },
            new Student
            {
                Id=5,
                Name="sneha",
                Age=21,
                Mark=50
            }
        );
    }
}
   