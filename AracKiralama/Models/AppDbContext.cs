using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RentalLog> RentalLogs { get; set; }
        public DbSet<Review> Reviews { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Brand).WithMany(b => b.Cars)
                .HasForeignKey(c => c.BrandId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Car>()
                .HasOne(c => c.Category).WithMany(k => k.Cars)
                .HasForeignKey(c => c.CategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Car).WithMany(c => c.Rentals)
                .HasForeignKey(r => r.CarId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.User).WithMany(u => u.Rentals)
                .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.PickupLocation).WithMany()
                .HasForeignKey(r => r.PickupLocationId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.ReturnLocation).WithMany()
                .HasForeignKey(r => r.ReturnLocationId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Location).WithMany()
                .HasForeignKey(e => e.LocationId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.AppUser).WithMany()
                .HasForeignKey(e => e.AppUserId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<RentalLog>()
                .HasOne(l => l.Rental).WithMany(r => r.Logs)
                .HasForeignKey(l => l.RentalId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(v => v.Rental).WithOne(r => r.Review)
                .HasForeignKey<Review>(v => v.RentalId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne(v => v.Car).WithMany(c => c.Reviews)
                .HasForeignKey(v => v.CarId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(v => v.User).WithMany()
                .HasForeignKey(v => v.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Car>().HasIndex(c => c.Plate).IsUnique();
            modelBuilder.Entity<Rental>().Property(r => r.ReservationCode).HasMaxLength(12);
            modelBuilder.Entity<Rental>().HasIndex(r => r.ReservationCode).IsUnique();

            modelBuilder.Seed();
        }
    }
}
