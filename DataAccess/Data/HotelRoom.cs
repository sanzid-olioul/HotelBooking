using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Data
{
    public class HotelRoom
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string RoomCategory { get; set; } = string.Empty;

        [Required]
        public int MaxGuestCount { get; set; }

        [Required]
        public int MaxAdultCount { get; set; }

        [Required]
        public int MaxChildCount { get; set; }

        [Required]
        public int BedCount { get; set; }

        [Required]
        public int FloorNumber { get; set; }

        [Required]
        public decimal MinNightlyRate { get; set; }

        [Required]
        public decimal MaxNightlyRate { get; set; }

        [NotMapped]
        public string RoomType
        {
            get => RoomCategory;
            set => RoomCategory = value;
        }

        [NotMapped]
        public int Occupancy
        {
            get => MaxGuestCount;
            set => MaxGuestCount = value;
        }

        [NotMapped]
        public decimal PricePerNightStart
        {
            get => MinNightlyRate;
            set => MinNightlyRate = value;
        }

        [NotMapped]
        public decimal PricePerNightEnd
        {
            get => MaxNightlyRate;
            set => MaxNightlyRate = value;
        }

        [NotMapped]
        public decimal PricePerNight => MinNightlyRate;

        [NotMapped]
        public double CustomerRating => ReviewRatings.Any()
            ? Math.Round(ReviewRatings.Average(r => r.Rating), 1)
            : 0;

        [NotMapped]
        public string Amenities
        {
            get
            {
                var amenityNames = RoomAmenities
                    .Where(x => x.HotelAmenity != null)
                    .Select(x => x.HotelAmenity!.Name);

                var complimentaryServiceNames = RoomServices
                    .Where(x => x.HotelService != null && x.ChargeType == RoomServiceChargeType.Included)
                    .Select(x => x.HotelService!.Name);

                return string.Join(", ", amenityNames.Concat(complimentaryServiceNames).Distinct());
            }
            set { }
        }

        [StringLength(100)]
        public string RoomSize { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? UpdatedDate { get; set; }

        [StringLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;

        public virtual ICollection<HotelRoomImage> HotelRoomImages { get; set; } = new List<HotelRoomImage>();

        public ICollection<RoomAmenity> RoomAmenities { get; set; } = new List<RoomAmenity>();

        public ICollection<RoomService> RoomServices { get; set; } = new List<RoomService>();

        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public virtual ICollection<ReviewRating> ReviewRatings { get; set; } = new List<ReviewRating>();
    }
}