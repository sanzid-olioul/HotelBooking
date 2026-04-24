using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Data
{
    public class BookingService
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int HotelServiceId { get; set; }

        /// <summary>
        /// Quantity of service (e.g., number of spa sessions)
        /// </summary>
        public int Quantity { get; set; } = 1;

        /// <summary>
        /// Price per unit at the time of booking
        /// </summary>
        [Required]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Total price for this service (UnitPrice * Quantity)
        /// </summary>
        [Required]
        public decimal TotalPrice { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime AddedOn { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }

        [ForeignKey("HotelServiceId")]
        public virtual HotelService? HotelService { get; set; }
    }
}
