namespace Models
{
    public class RoomServiceDTO
    {
        public int Id { get; set; }
        public int HotelRoomId { get; set; }
        public int HotelServiceId { get; set; }
        public string ChargeType { get; set; } = "PaidOptional";
        public string ServiceAvailability
        {
            get => ChargeType == "Included" ? "Complimentary" : "Optional";
            set => ChargeType = value == "Complimentary" ? "Included" : "PaidOptional";
        }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public HotelServiceDTO? HotelService { get; set; }
    }
}
