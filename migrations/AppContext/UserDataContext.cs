using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using migrations.Models;
using Microsoft.EntityFrameworkCore;


namespace migrations.AppContext
{
    
        public class UserDataContext : DbContext
        {
            public UserDataContext()
            { }
            public UserDataContext(DbContextOptions<UserDataContext> options)
                : base(options)
            {
            }

            public DbSet<Student> Students { get; set; }

            public DbSet<Employee> Employees { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseSqlServer("Server=PRASANTH;Database=UserDetails;Trusted_Connection=True;TrustServerCertificate=True;");
                }
            }
        }
}
