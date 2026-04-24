using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class ReviewRating
    {
        public int Id { get; set; }

        public int? BookingId { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        [Required]
        public int HotelRoomId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime ReviewedOn { get; set; } = DateTime.UtcNow;

        public virtual Booking? Booking { get; set; }

        public virtual HotelRoom? HotelRoom { get; set; }

        public virtual ApplicationUser? User { get; set; }
    }
}
