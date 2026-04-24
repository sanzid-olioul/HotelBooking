using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class ReviewRatingDTO
    {
        public int Id { get; set; }

        public int? BookingId { get; set; }

        public int HotelRoomId { get; set; }

        public string? UserId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }

        public DateTime ReviewedOn { get; set; }
    }
}
