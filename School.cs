using Microsoft.EntityFrameworkCore;
using System;

namespace StudentCodeFirstApp
{
    public class School : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;"
            )
            .EnableSensitiveDataLogging()   // shows data in exceptions
            .EnableDetailedErrors();        // shows full stack trace
        }
    }
}
