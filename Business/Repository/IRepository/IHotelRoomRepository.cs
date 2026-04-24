using Models;

namespace Business.Repository.IRepository
{
    public interface IHotelRoomRepository
    {
        Task<HotelRoomDTO> CreateHotelRoom(HotelRoomDTO hotelRoomDTO);
        Task<HotelRoomDTO> UpdateHotelRoom(int roomId, HotelRoomDTO hotelRoomDTO);
        Task<HotelRoomDTO> GetHotelRoom(int roomId);
        Task<int> DeleteHotelRoom(int roomId);
        Task<IEnumerable<HotelRoomDTO>> GetAllHotelRooms();
        Task<HotelRoomDTO> GetHotelRoomById(int roomNumber);
        Task<bool> IsRoomNumberUnique(string roomNumber, int roomId = 0);
    }
}