using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Contexts
{
    internal class CompanyDbContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=CompanyDatabase;Trusted_Connection=true;TrustServerCertificate=true");
           // optionsBuilder.UseSqlServer("DataSource=.;Intial_Catlog=CompanyDatabase;Integrated_Security=true;");
           
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Product> Products { get; set; }

    }
}
