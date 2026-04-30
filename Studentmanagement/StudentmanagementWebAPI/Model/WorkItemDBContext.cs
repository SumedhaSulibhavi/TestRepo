using Microsoft.EntityFrameworkCore;
using StudentmanagementWebAPI.Model;
using System.Runtime.CompilerServices;

namespace StudentManagementWebAPI.Model
{
    public class WorkItemDbContext : DbContext
    {
        
        public WorkItemDbContext(DbContextOptions<WorkItemDbContext> options)
            : base(options)
        {
        }

        public DbSet<WorkItem> WorkItems { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Tags> Tags { get; set; }

    }
}
