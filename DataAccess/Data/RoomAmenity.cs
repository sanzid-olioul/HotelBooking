using System;

namespace DataAccess.Data
{
    public class RoomAmenity
    {
        // 🔑 Composite Key (configured in DbContext)
        public int HotelRoomId { get; set; }
        public HotelRoom HotelRoom { get; set; } = null!;

        public int HotelAmenityId { get; set; }
        public HotelAmenity HotelAmenity { get; set; } = null!;
    }
}