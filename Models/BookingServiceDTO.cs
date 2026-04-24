using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class BookingServiceDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int HotelServiceId { get; set; }
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        [StringLength(500)]
        public string? Notes { get; set; }
        public DateTime AddedOn { get; set; }
        public HotelServiceDTO? HotelService { get; set; }
    }
}
