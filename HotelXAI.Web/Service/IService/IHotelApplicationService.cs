namespace HotelXAI.Web.Service.IService
{
    public interface IHotelApplicationService
    {
        Task<List<Models.HotelRoomDTO>> GetAvailableRoomsAsync();
        Task<Models.HotelRoomDTO?> GetRoomDetailsAsync(int roomId);
        Task<Models.HotelRoomDTO?> CreateRoomAsync(Models.HotelRoomDTO roomDTO, List<int>? amenityIds = null);
        Task<Models.HotelRoomDTO?> UpdateRoomAsync(int roomId, Models.HotelRoomDTO roomDTO);
        Task<int> DeleteRoomAsync(int roomId);
        Task<List<Models.HotelRoomDTO>> SearchRoomsAsync(
            decimal? maxPrice = null,
            int? occupancy = null,
            double? minRating = null,
            string? roomType = null,
            List<int>? amenityIds = null);
        Task<List<Models.HotelRoomDTO>> SearchRoomsByDateAsync(
            DateTime checkInDate,
            DateTime checkOutDate,
            decimal? maxPrice = null,
            int? occupancy = null,
            double? minRating = null,
            string? roomType = null,
            List<int>? amenityIds = null);
        Task<List<Models.HotelAmenityDTO>> GetAllAmenitiesAsync();
        Task<List<string>> GetRoomTypesAsync();
        Task<(decimal min, decimal max)> GetPriceRangeAsync();
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkInDate, DateTime checkOutDate);
    }
}
