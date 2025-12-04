using CarManagementSystem.Configuration.Entities;
using CarManagementSystem.Data;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarManagementSystem.Data
{
    public class CarManagementSystemContext(DbContextOptions<CarManagementSystemContext> options) : IdentityDbContext<CarManagementSystemUser>(options)
    {

        public DbSet<CarManagementSystem.Domain.Make> Make { get; set; } = default!;
        public DbSet<CarManagementSystem.Domain.Model> Model { get; set; } = default!;
        public DbSet<CarManagementSystem.Domain.Colour> Colour { get; set; } = default!;
        public DbSet<CarManagementSystem.Domain.Customer> Customer { get; set; } = default!;
        public DbSet<CarManagementSystem.Domain.Vehicle> Vehicle { get; set; } = default!;
        public DbSet<CarManagementSystem.Domain.Booking> Booking { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new ColourSeed());
            builder.ApplyConfiguration(new MakeSeed());
            builder.ApplyConfiguration(new ModelSeed());
            builder.ApplyConfiguration(new UserSeed());
            builder.ApplyConfiguration(new RoleSeed());
            builder.ApplyConfiguration(new UserRoleSeed());
        }
    }
}
