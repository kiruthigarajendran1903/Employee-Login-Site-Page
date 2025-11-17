using EmployeeDataDbAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDataDbAPI.Data
{
   
        public class EmployeeDbContext : DbContext
        {
            public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }

            public DbSet<User> Users { get; set; }
            public DbSet<Employee> Employees { get; set; }
        }
    }

