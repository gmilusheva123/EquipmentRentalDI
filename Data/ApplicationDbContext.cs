using EquipmentRental.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EquipmentItem> EquipmentItems { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            builder.Entity<RentalRequest>()
                .HasOne(r => r.User)
                .WithMany(u => u.RentalRequests)
                .HasForeignKey(r => r.UserId);

            builder.Entity<RentalRequestItem>()
                .HasOne(ri => ri.RentalRequest)
                .WithMany(r => r.Items)
                .HasForeignKey(ri => ri.RentalRequestId);

            builder.Entity<RentalRequestItem>()
                .HasOne(ri => ri.EquipmentItem)
                .WithMany()
                .HasForeignKey(ri => ri.EquipmentItemId);

            builder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" }
            );
        }
    }
}
