using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Registration.Model;

namespace Registration.DAL
{
   
        public class RegistrationContext : DbContext
        {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Registration;Trusted_Connection=True;");
        }
        public RegistrationContext(DbContextOptions<RegistrationContext> options)
                : base(options)
            {
            }
        public RegistrationContext() { }
        public DbSet<UserModel> Users { get; set; }
            public DbSet<LoginModel> Login { get; set; }
        }
    }

