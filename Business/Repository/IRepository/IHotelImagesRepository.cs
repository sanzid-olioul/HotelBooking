using Models;

namespace Business.Repository.IRepository
{
    public interface IHotelImagesRepository
    {
        Task<int> CreateHotelRoomImage(HotelRoomImageDTO image);
        Task<int> DeleteHotelRoomImageByImageId(int imageId);
        Task<int> DeleteHotelRoomImageByRoomId(int roomId);
        Task<int> DeleteHotelRoomImageByUrl(int roomId, string imageUrl);
        Task<IEnumerable<HotelRoomImageDTO>> GetHotelRoomImages(int roomId);
    }
}