using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class BookingDTO
    {
        public int Id { get; set; }

        public int HotelRoomId { get; set; }

        public string? UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 20)]
        public int NumberOfGuests { get; set; }

        [StringLength(500)]
        public string? SpecialRequests { get; set; }

        public decimal RoomRatePerNight { get; set; }

        public decimal ServicesTotal { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Confirmed";

        public DateTime BookedOn { get; set; }

        public DateTime? CancelledOn { get; set; }

        public HotelRoomDTO? Room { get; set; }

        public List<BookingServiceDTO> SelectedServices { get; set; } = new List<BookingServiceDTO>();

        public int NumberOfNights => CheckOutDate > CheckInDate
            ? (int)(CheckOutDate - CheckInDate).TotalDays
            : 0;

        public decimal ServicesCost => SelectedServices.Sum(s => s.TotalPrice);

        public decimal RoomCost => NumberOfNights > 0 ? (RoomRatePerNight * NumberOfNights) : 0;
    }
}
