using Models;

namespace Business.Repository.IRepository
{
    public interface IHotelServiceRepository
    {
        Task<IEnumerable<HotelServiceDTO>> GetAllServices();
        Task<HotelServiceDTO> GetServiceById(int serviceId);
        Task<HotelServiceDTO> CreateService(HotelServiceDTO serviceDTO);
        Task<HotelServiceDTO> UpdateService(int serviceId, HotelServiceDTO serviceDTO);
        Task<int> DeleteService(int serviceId);
        Task<bool> IsServiceNameUnique(string name, int serviceId = 0);
        Task<IEnumerable<HotelServiceDTO>> GetAvailableServices();
        Task<IEnumerable<RoomServiceDTO>> GetServicesByRoomId(int roomId);
        Task<RoomServiceDTO> AddServiceToRoom(int roomId, int serviceId, string availability);
        Task RemoveServiceFromRoom(int roomId, int serviceId);
        Task<IEnumerable<HotelServiceDTO>> GetComplimentaryServicesByRoomId(int roomId);
        Task<IEnumerable<HotelServiceDTO>> GetOptionalServicesByRoomId(int roomId);
        Task<IEnumerable<BookingServiceDTO>> GetServicesByBookingId(int bookingId);
        Task<BookingServiceDTO> AddServiceToBooking(int bookingId, int serviceId, int quantity = 1, string? notes = null);
        Task RemoveServiceFromBooking(int bookingId, int serviceId);
        Task<decimal> GetBookingServicesCost(int bookingId);
    }
}
