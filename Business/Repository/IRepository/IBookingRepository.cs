using Models;

namespace Business.Repository.IRepository
{
    public interface IBookingRepository
    {
        Task<IEnumerable<BookingDTO>> GetAllBookings();
        Task<BookingDTO?> GetBookingById(int id);
        Task<IEnumerable<BookingDTO>> GetBookingsByRoom(int roomId);
        Task<IEnumerable<BookingDTO>> GetBookingsByDateRange(DateTime startDate, DateTime endDate);
        Task<IEnumerable<BookingDTO>> GetOverlappingBookings(int roomId, DateTime checkIn, DateTime checkOut);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
        Task<BookingDTO> CreateBooking(BookingDTO bookingDTO);
        Task<BookingDTO> UpdateBooking(BookingDTO bookingDTO);
        Task<bool> CancelBooking(int bookingId);
        Task<MonthlyOccupancySummary> GetMonthlyOccupancy(int roomId, int year, int month);
        Task<Dictionary<int, MonthlyOccupancySummary>> GetAllRoomsMonthlyOccupancy(int year, int month);
        Task<bool> DeleteBooking(int bookingId);
    }

    public class MonthlyOccupancySummary
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public int TotalDaysOccupied { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public double OccupancyPercentage => (TotalDaysOccupied * 100.0) / DateTime.DaysInMonth(Year, Month);
    }
}
