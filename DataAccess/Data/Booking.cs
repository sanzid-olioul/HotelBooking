using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class Booking
    {
        public int Id { get; set; }

        public int HotelRoomId { get; set; }

        public virtual HotelRoom? HotelRoom { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }

        [StringLength(100)]
        public string GuestName { get; set; } = string.Empty;

        [StringLength(255)]
        [EmailAddress]
        public string GuestEmail { get; set; } = string.Empty;

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int NumberOfGuests { get; set; }

        [StringLength(500)]
        public string? SpecialRequests { get; set; }

        public decimal RoomRatePerNight { get; set; }

        public decimal ServicesTotal { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

        public DateTime BookedOn { get; set; } = DateTime.UtcNow;

        public DateTime? CancelledOn { get; set; }

        public int NumberOfNights => (int)(CheckOutDate - CheckInDate).TotalDays;

        public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();

        public ICollection<ReviewRating> ReviewRatings { get; set; } = new List<ReviewRating>();
    }

    public enum BookingStatus
    {
        Pending = 0,
        Confirmed = 1,
        CheckedIn = 2,
        CheckedOut = 3,
        Cancelled = 4
    }
}
