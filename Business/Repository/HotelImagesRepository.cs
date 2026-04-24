using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class HotelImagesRepository : IHotelImagesRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public HotelImagesRepository(ApplicationDbContext db, IMapper mapper)
        {
            _mapper = mapper;
            _db = db;
        }

        public async Task<int> CreateHotelRoomImage(HotelRoomImageDTO imageDTO)
        {
            var image = _mapper.Map<HotelRoomImage>(imageDTO);

            await _db.HotelRoomImages.AddAsync(image);

            return await _db.SaveChangesAsync();
        }

        public async Task<int> DeleteHotelRoomImageByImageId(int imageId)
        {
            var image = await _db.HotelRoomImages.FindAsync(imageId);

            if (image == null)
            {
                return 0;
            }

            _db.HotelRoomImages.Remove(image);
            return await _db.SaveChangesAsync();
        }

        public async Task<int> DeleteHotelRoomImageByRoomId(int roomId)
        {
            var imageList = await _db.HotelRoomImages
                .Where(x => x.RoomId == roomId)
                .ToListAsync();

            if (imageList == null || !imageList.Any())
            {
                return 0;
            }

            _db.HotelRoomImages.RemoveRange(imageList);
            return await _db.SaveChangesAsync();
        }

        public async Task<int> DeleteHotelRoomImageByUrl(int roomId, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return 0;
            }

            var image = await _db.HotelRoomImages
                .FirstOrDefaultAsync(x => x.RoomId == roomId && x.RoomImageUrl == imageUrl);

            if (image == null)
            {
                return 0;
            }

            _db.HotelRoomImages.Remove(image);
            return await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<HotelRoomImageDTO>> GetHotelRoomImages(int roomId)
        {
            var images = await _db.HotelRoomImages
                .Where(x => x.RoomId == roomId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<HotelRoomImageDTO>>(images);
        }
    }
}