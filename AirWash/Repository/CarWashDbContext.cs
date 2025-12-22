using AirWash.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Tools;

namespace AirWash.Repository
{
    public class CarWashDbContext : DbContext
    {
        public CarWashDbContext(DbContextOptions<CarWashDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<CarWashService> CarWashServices { get; set; }
        public DbSet<CarWashLocation> CarWashLocations { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Car → User
            //modelBuilder.Entity<Car>()
            //    .HasOne(c => c.User)
            //    .WithMany(b => b.Cars)
            //    .HasForeignKey(c => c.UserId)
            //    .OnDelete(DeleteBehavior.Restrict); // Prevents cascade

            //    // User → Booking
            //    modelBuilder.Entity<User>()
            //        .HasOne(b => b.Bookings)
            //        .WithMany()
            //        .HasForeignKey(b => b.UserId)
            //        .OnDelete(DeleteBehavior.Restrict); // Prevents cascade

            //    // Booking → Car
            //    modelBuilder.Entity<Booking>()
            //        .HasOne(b => b.Car)
            //        .WithMany()
            //        .HasForeignKey(b => b.CarId)
            //        .OnDelete(DeleteBehavior.Restrict); // Prevents cascade

            //    // Booking → CarWashService
            //    modelBuilder.Entity<Booking>()
            //        .HasOne(b => b.CarWashService)
            //        .WithMany()
            //        .HasForeignKey(b => b.CarWashServiceId)
            //        .OnDelete(DeleteBehavior.Restrict);

            //    // Booking → CarWashLocation
            //    modelBuilder.Entity<Booking>()
            //        .HasOne(b => b.CarWashLocation)
            //        .WithMany()
            //        .HasForeignKey(b => b.CarWashLocationId)
            //        .OnDelete(DeleteBehavior.Restrict);

            //    // Booking → Payment
            //    modelBuilder.Entity<Booking>()
            //        .HasOne(b => b.Payment)
            //        .WithMany()
            //        .HasForeignKey(b => b.PaymentId)
            //        .OnDelete(DeleteBehavior.Restrict);

            //    // Decimal precision for Price and Amount
            //    modelBuilder.Entity<CarWashService>()
            //        .Property(c => c.Price)
            //        .HasPrecision(18, 2);

            //    modelBuilder.Entity<Payment>()
            //        .Property(p => p.Amount)
            //        .HasPrecision(18, 2);

            //    base.OnModelCreating(modelBuilder);
        }
        }
}
