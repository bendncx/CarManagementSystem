using CarManagementSystem.Configuration.Entities;
using CarManagementSystem.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarManagementSystem.Data
{
    public class CarManagementSystemContext : DbContext
    {
        public CarManagementSystemContext (DbContextOptions<CarManagementSystemContext> options)
            : base(options)
        {
        }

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
        }

       
    }
}
