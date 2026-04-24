using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Data
{
    public enum RoomServiceChargeType
    {
        Included = 0,
        PaidOptional = 1
    }

    public class RoomService
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HotelRoomId { get; set; }

        [Required]
        public int HotelServiceId { get; set; }

        [Required]
        public RoomServiceChargeType ChargeType { get; set; } = RoomServiceChargeType.PaidOptional;

        [NotMapped]
        public string ServiceAvailability
        {
            get => ChargeType == RoomServiceChargeType.Included ? "Complimentary" : "Optional";
            set => ChargeType = string.Equals(value, "Complimentary", StringComparison.OrdinalIgnoreCase)
                ? RoomServiceChargeType.Included
                : RoomServiceChargeType.PaidOptional;
        }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("HotelRoomId")]
        public virtual HotelRoom? HotelRoom { get; set; }

        [ForeignKey("HotelServiceId")]
        public virtual HotelService? HotelService { get; set; }
    }
}
