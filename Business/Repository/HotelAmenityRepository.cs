using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class HotelAmenityRepository : IHotelAmenityRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public HotelAmenityRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HotelAmenityDTO>> GetAllHotelAmenities()
        {
            var amenities = await _db.HotelAmenities
                .OrderBy(x => x.Name)
                .ToListAsync();
            return _mapper.Map<IEnumerable<HotelAmenityDTO>>(amenities);
        }

        public async Task<HotelAmenityDTO> GetHotelAmenity(int amenityId)
        {
            var amenity = await _db.HotelAmenities.FirstOrDefaultAsync(x => x.Id == amenityId);

            if (amenity == null)
            {
                return new HotelAmenityDTO();
            }

            return _mapper.Map<HotelAmenityDTO>(amenity);
        }

        public async Task<HotelAmenityDTO> CreateHotelAmenity(HotelAmenityDTO amenityDTO)
        {
            var amenity = _mapper.Map<HotelAmenity>(amenityDTO);
            amenity.IconName = string.IsNullOrWhiteSpace(amenity.IconName) ? "fa fa-star" : amenity.IconName.Trim();
            amenity.CreatedDate = DateTime.UtcNow;
            amenity.CreatedBy = string.Empty;

            var addedAmenity = await _db.HotelAmenities.AddAsync(amenity);
            await _db.SaveChangesAsync();

            return _mapper.Map<HotelAmenityDTO>(addedAmenity.Entity);
        }

        public async Task<HotelAmenityDTO> UpdateHotelAmenity(int amenityId, HotelAmenityDTO amenityDTO)
        {
            var amenityFromDb = await _db.HotelAmenities.FirstOrDefaultAsync(x => x.Id == amenityId);

            if (amenityFromDb == null)
            {
                return new HotelAmenityDTO();
            }

            amenityFromDb.Name = amenityDTO.Name;
            amenityFromDb.IconName = string.IsNullOrWhiteSpace(amenityDTO.IconName) ? "fa fa-star" : amenityDTO.IconName.Trim();
            amenityFromDb.Description = amenityDTO.Description;
            amenityFromDb.IsAvailable = amenityDTO.IsAvailable;
            amenityFromDb.UpdatedDate = DateTime.UtcNow;
            amenityFromDb.UpdatedBy = string.Empty;

            await _db.SaveChangesAsync();

            return _mapper.Map<HotelAmenityDTO>(amenityFromDb);
        }

        public async Task<int> DeleteHotelAmenity(int amenityId)
        {
            var amenity = await _db.HotelAmenities.FindAsync(amenityId);

            if (amenity == null)
            {
                return 0;
            }

            _db.HotelAmenities.Remove(amenity);
            return await _db.SaveChangesAsync();
        }

        public async Task<bool> IsAmenityNameUnique(string name, int amenityId = 0)
        {
            if (amenityId == 0)
            {
                return !await _db.HotelAmenities.AnyAsync(x => x.Name.ToLower() == name.ToLower());
            }

            return !await _db.HotelAmenities.AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.Id != amenityId);
        }
    }
}