using Microsoft.EntityFrameworkCore;
using LabOTP_24.Entities;

namespace LabOTP_24.Data
{
    public class DataContext : DbContext
    {
        private readonly string _connectionString;

        public DataContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(_connectionString);
            }
        }

        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomCategory> RoomCategories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Stay> Stays { get; set; }
        public DbSet<ServiceProvision> ServiceProvisions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasOne<RoomCategory>().WithMany().HasForeignKey(r => r.RoomCategoryId);
            modelBuilder.Entity<Booking>().HasOne<Guest>().WithMany().HasForeignKey(b => b.GuestId);
            modelBuilder.Entity<Booking>().HasOne<Room>().WithMany().HasForeignKey(b => b.RoomId);
            modelBuilder.Entity<Stay>().HasOne<Booking>().WithMany().HasForeignKey(s => s.BookingId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Stay>().HasOne<Guest>().WithMany().HasForeignKey(s => s.GuestId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Stay>().HasOne<Room>().WithMany().HasForeignKey(s => s.RoomId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Payment>().HasOne<Stay>().WithMany().HasForeignKey(p => p.StayId);
            modelBuilder.Entity<ServiceProvision>().HasOne<Stay>().WithMany().HasForeignKey(sp => sp.StayId);
            modelBuilder.Entity<ServiceProvision>().HasOne<Service>().WithMany().HasForeignKey(sp => sp.ServiceId);
        }
    }
}