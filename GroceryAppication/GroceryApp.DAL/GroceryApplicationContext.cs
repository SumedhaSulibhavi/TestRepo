using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using GroceryApp.Model;

namespace GroceryApp.DAL
{

        public class GroceryApplicationContext : DbContext
        {
        
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GroceryDB;Trusted_Connection=True;");
            }

            
            public GroceryApplicationContext(DbContextOptions<GroceryApplicationContext> options)
                : base(options)
            {
            }

        
            public GroceryApplicationContext() { }

          
            public DbSet<UserModel> Users { get; set; }

            public DbSet<GroceryModel> Groceries { get; set; }

            public DbSet<CategoryModel> Categories { get; set; }
        }
    }

