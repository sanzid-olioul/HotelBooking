using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<HotelRoom> HotelRooms { get; set; }
        public DbSet<HotelRoomImage> HotelRoomImages { get; set; }
        public DbSet<HotelAmenity> HotelAmenities { get; set; }
        public DbSet<RoomAmenity> RoomAmenities { get; set; }
        public DbSet<HotelService> HotelServices { get; set; }
        public DbSet<RoomService> RoomServices { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<NewsletterSubscription> NewsletterSubscriptions { get; set; }
        public DbSet<SiteSettings> SiteSettings { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingService> BookingServices { get; set; }
        public DbSet<ReviewRating> ReviewRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HotelRoom>()
                .Property(r => r.MinNightlyRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HotelRoom>()
                .Property(r => r.MaxNightlyRate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HotelRoom>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();

            modelBuilder.Entity<RoomAmenity>()
                .HasKey(ra => new { ra.HotelRoomId, ra.HotelAmenityId });

            modelBuilder.Entity<RoomAmenity>()
                .HasOne(ra => ra.HotelRoom)
                .WithMany(r => r.RoomAmenities)
                .HasForeignKey(ra => ra.HotelRoomId);

            modelBuilder.Entity<RoomAmenity>()
                .HasOne(ra => ra.HotelAmenity)
                .WithMany(a => a.RoomAmenities)
                .HasForeignKey(ra => ra.HotelAmenityId);

            // Configure Booking entity
            modelBuilder.Entity<Booking>()
                .Property(b => b.RoomRatePerNight)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Booking>()
                .Property(b => b.ServicesTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.HotelRoom)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.HotelRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.HotelRoomId, b.CheckInDate, b.CheckOutDate });

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.Status);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure RoomService entity
            modelBuilder.Entity<RoomService>()
                .HasOne(rs => rs.HotelRoom)
                .WithMany(r => r.RoomServices)
                .HasForeignKey(rs => rs.HotelRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RoomService>()
                .HasOne(rs => rs.HotelService)
                .WithMany(s => s.RoomServices)
                .HasForeignKey(rs => rs.HotelServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RoomService>()
                .Property(rs => rs.ChargeType)
                .HasConversion<int>();

            modelBuilder.Entity<RoomService>()
                .HasIndex(rs => new { rs.HotelRoomId, rs.HotelServiceId })
                .IsUnique();

            // Configure HotelService pricing
            modelBuilder.Entity<HotelService>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            // Configure BookingService entity
            modelBuilder.Entity<BookingService>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingServices)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingService>()
                .HasOne(bs => bs.HotelService)
                .WithMany(s => s.BookingServices)
                .HasForeignKey(bs => bs.HotelServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookingService>()
                .Property(bs => bs.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BookingService>()
                .Property(bs => bs.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BookingService>()
                .HasIndex(bs => new { bs.BookingId, bs.HotelServiceId })
                .IsUnique();

            modelBuilder.Entity<ReviewRating>()
                .HasOne(r => r.Booking)
                .WithMany(b => b.ReviewRatings)
                .HasForeignKey(r => r.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ReviewRating>()
                .HasOne(r => r.HotelRoom)
                .WithMany(room => room.ReviewRatings)
                .HasForeignKey(r => r.HotelRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReviewRating>()
                .HasOne(r => r.User)
                .WithMany(u => u.ReviewRatings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ReviewRating>()
                .HasIndex(r => r.BookingId);

            modelBuilder.Entity<ReviewRating>()
                .HasIndex(r => new { r.HotelRoomId, r.ReviewedOn });
        }
    }
}