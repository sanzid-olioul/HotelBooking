using Models;

namespace Business.Repository.IRepository
{
    public interface IHotelAmenityRepository
    {
        Task<IEnumerable<HotelAmenityDTO>> GetAllHotelAmenities();
        Task<HotelAmenityDTO> GetHotelAmenity(int amenityId);
        Task<HotelAmenityDTO> CreateHotelAmenity(HotelAmenityDTO amenityDTO);
        Task<HotelAmenityDTO> UpdateHotelAmenity(int amenityId, HotelAmenityDTO amenityDTO);
        Task<int> DeleteHotelAmenity(int amenityId);
        Task<bool> IsAmenityNameUnique(string name, int amenityId = 0);
    }
}