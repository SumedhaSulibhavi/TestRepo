using Microsoft.EntityFrameworkCore;
using StudentManagementWebAPI.Model;

namespace StudentmanagementWebAPI.Model
{
    public class UserItemDBContext : DbContext
    {
        public UserItemDBContext(DbContextOptions<UserItemDBContext> options)
            : base(options)
        {
        }

        public DbSet<UserInfo> Users { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }

        public DbSet<UserLog> UserLogs { get; set; }

        public DbSet<UserAddress> UserAddresses { get; set; }

        public DbSet<UserProfile> Profiles { get; set; }

        public DbSet<UserAudit> UserAudits { get; set; }

        public DbSet<Feedback> UserFeedbacks { get; set; }


    }
}
