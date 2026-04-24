using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class HotelRoomDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter room name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter room number")]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter room type")]
        public string RoomCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter max guests")]
        [Range(1, 20, ErrorMessage = "Max guests must be between 1 and 20")]
        public int MaxGuestCount { get; set; }

        [Required(ErrorMessage = "Please enter max adults")]
        [Range(1, 20, ErrorMessage = "Max adults must be between 1 and 20")]
        public int MaxAdultCount { get; set; }

        [Required(ErrorMessage = "Please enter max children")]
        [Range(0, 20, ErrorMessage = "Max children must be between 0 and 20")]
        public int MaxChildCount { get; set; }

        [Required(ErrorMessage = "Please enter number of beds")]
        [Range(1, 10, ErrorMessage = "Beds must be between 1 and 10")]
        public int BedCount { get; set; }

        [Required(ErrorMessage = "Please enter floor number")]
        [Range(0, 200, ErrorMessage = "Floor number is invalid")]
        public int FloorNumber { get; set; }

        [Required(ErrorMessage = "Please enter price per night")]
        [Range(1, 1000, ErrorMessage = "Price must be between 1 and 1000")]
        public decimal MinNightlyRate { get; set; }

        [Required(ErrorMessage = "Please enter price per night")]
        [Range(1, 1000, ErrorMessage = "Price must be between 1 and 1000")]
        public decimal MaxNightlyRate { get; set; }

        public string RoomType
        {
            get => RoomCategory;
            set => RoomCategory = value;
        }

        public int Occupancy
        {
            get => MaxGuestCount;
            set => MaxGuestCount = value;
        }

        public decimal PricePerNightStart
        {
            get => MinNightlyRate;
            set => MinNightlyRate = value;
        }

        public decimal PricePerNightEnd
        {
            get => MaxNightlyRate;
            set => MaxNightlyRate = value;
        }

        // Backward-compatible UI field. The value is stored in Start/End range in the entity.
        public decimal PricePerNight
        {
            get => MinNightlyRate;
            set
            {
                MinNightlyRate = value;
                if (MaxNightlyRate <= 0)
                {
                    MaxNightlyRate = value;
                }
            }
        }

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        public double CustomerRating { get; set; }

        public int TotalReviews { get; set; }

        public string Amenities => string.Join(", ", AmenitiesList.Select(x => x.Name).Distinct());
        public string RoomSize { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public List<int> AmenityIds { get; set; } = new List<int>();
        public List<HotelAmenityDTO> AmenitiesList { get; set; } = new List<HotelAmenityDTO>();
        public virtual ICollection<HotelRoomImageDTO> HotelRoomImages { get; set; } = new List<HotelRoomImageDTO>();
        public List<string> ImageUrls { get; set; } = new List<string>();
        public List<RoomServiceDTO> RoomServices { get; set; } = new List<RoomServiceDTO>();
        public List<HotelServiceDTO> ComplimentaryServices { get; set; } = new List<HotelServiceDTO>();
        public List<HotelServiceDTO> OptionalServices { get; set; } = new List<HotelServiceDTO>();
    }
}