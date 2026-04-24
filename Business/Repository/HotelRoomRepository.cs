using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class HotelRoomRepository : IHotelRoomRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public HotelRoomRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<HotelRoomDTO> CreateHotelRoom(HotelRoomDTO hotelRoomDTO)
        {
            var hotelRoom = _mapper.Map<HotelRoom>(hotelRoomDTO);
            hotelRoom.MaxNightlyRate = hotelRoomDTO.MaxNightlyRate > 0
                ? hotelRoomDTO.MaxNightlyRate
                : hotelRoomDTO.MinNightlyRate;
            hotelRoom.CreatedDate = DateTime.UtcNow;
            hotelRoom.CreatedBy = string.Empty;

            var addedHotelRoom = await _db.HotelRooms.AddAsync(hotelRoom);
            await _db.SaveChangesAsync();

            if (hotelRoomDTO.AmenityIds != null && hotelRoomDTO.AmenityIds.Any())
            {
                var roomAmenities = hotelRoomDTO.AmenityIds
                    .Distinct()
                    .Select(amenityId => new RoomAmenity
                    {
                        HotelRoomId = addedHotelRoom.Entity.Id,
                        HotelAmenityId = amenityId
                    })
                    .ToList();

                await _db.RoomAmenities.AddRangeAsync(roomAmenities);
                await _db.SaveChangesAsync();
            }

            return await GetHotelRoom(addedHotelRoom.Entity.Id);
        }

        public async Task<IEnumerable<HotelRoomDTO>> GetAllHotelRooms()
        {
            var roomList = await _db.HotelRooms
                .Include(x => x.HotelRoomImages)
                .Include(x => x.RoomAmenities)
                .ThenInclude(x => x.HotelAmenity)
                .Include(x => x.RoomServices)
                .ThenInclude(x => x.HotelService)
                .Include(x => x.ReviewRatings)
                .ToListAsync();

            return roomList.Select(MapRoomToDto).ToList();
        }

        public async Task<int> DeleteHotelRoom(int roomId)
        {
            var roomDetails = await _db.HotelRooms
                .Include(x => x.HotelRoomImages)
                .Include(x => x.RoomAmenities)
                .FirstOrDefaultAsync(x => x.Id == roomId);

            if (roomDetails == null)
            {
                return 0;
            }

            if (roomDetails.HotelRoomImages != null && roomDetails.HotelRoomImages.Any())
            {
                _db.HotelRoomImages.RemoveRange(roomDetails.HotelRoomImages);
            }

            if (roomDetails.RoomAmenities != null && roomDetails.RoomAmenities.Any())
            {
                _db.RoomAmenities.RemoveRange(roomDetails.RoomAmenities);
            }

            _db.HotelRooms.Remove(roomDetails);
            return await _db.SaveChangesAsync();
        }

        public async Task<HotelRoomDTO> GetHotelRoom(int roomId)
        {
            var room = await _db.HotelRooms
                .Include(x => x.HotelRoomImages)
                .Include(x => x.RoomAmenities)
                .ThenInclude(x => x.HotelAmenity)
                .Include(x => x.RoomServices)
                .ThenInclude(x => x.HotelService)
                .Include(x => x.ReviewRatings)
                .FirstOrDefaultAsync(x => x.Id == roomId);

            if (room == null)
            {
                return new HotelRoomDTO();
            }

            return MapRoomToDto(room);
        }

        public async Task<bool> IsRoomNumberUnique(string roomNumber, int roomId = 0)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(roomNumber))
                {
                    return false;
                }

                roomNumber = roomNumber.Trim().ToLower();

                if (roomId == 0)
                {
                    return !await _db.HotelRooms.AnyAsync(x =>
                        x.RoomNumber.ToLower() == roomNumber);
                }

                return !await _db.HotelRooms.AnyAsync(x =>
                    x.RoomNumber.ToLower() == roomNumber && x.Id != roomId);
            }
            catch
            {
                return false;
            }
        }

        public async Task<HotelRoomDTO> UpdateHotelRoom(int roomId, HotelRoomDTO hotelRoomDTO)
        {
            var roomFromDb = await _db.HotelRooms
                .Include(x => x.HotelRoomImages)
                .Include(x => x.RoomAmenities)
                .FirstOrDefaultAsync(x => x.Id == roomId);

            if (roomFromDb == null)
            {
                return new HotelRoomDTO();
            }

            roomFromDb.Name = hotelRoomDTO.Name;
            roomFromDb.RoomNumber = hotelRoomDTO.RoomNumber;
            roomFromDb.RoomCategory = hotelRoomDTO.RoomCategory;
            roomFromDb.MaxGuestCount = hotelRoomDTO.MaxGuestCount;
            roomFromDb.MaxAdultCount = hotelRoomDTO.MaxAdultCount;
            roomFromDb.MaxChildCount = hotelRoomDTO.MaxChildCount;
            roomFromDb.BedCount = hotelRoomDTO.BedCount;
            roomFromDb.FloorNumber = hotelRoomDTO.FloorNumber;
            roomFromDb.MinNightlyRate = hotelRoomDTO.MinNightlyRate;
            roomFromDb.MaxNightlyRate = hotelRoomDTO.MaxNightlyRate > 0
                ? hotelRoomDTO.MaxNightlyRate
                : hotelRoomDTO.MinNightlyRate;
            roomFromDb.RoomSize = hotelRoomDTO.RoomSize;
            roomFromDb.Description = hotelRoomDTO.Description;
            roomFromDb.ImageUrl = hotelRoomDTO.ImageUrl;
            roomFromDb.IsAvailable = hotelRoomDTO.IsAvailable;

            roomFromDb.UpdatedDate = DateTime.UtcNow;
            roomFromDb.UpdatedBy = string.Empty;

            var selectedAmenityIds = hotelRoomDTO.AmenityIds?.Distinct().ToHashSet() ?? new HashSet<int>();
            var currentAmenityIds = roomFromDb.RoomAmenities.Select(x => x.HotelAmenityId).ToHashSet();

            var amenitiesToRemove = roomFromDb.RoomAmenities
                .Where(x => !selectedAmenityIds.Contains(x.HotelAmenityId))
                .ToList();

            if (amenitiesToRemove.Any())
            {
                _db.RoomAmenities.RemoveRange(amenitiesToRemove);
            }

            var amenitiesToAdd = selectedAmenityIds
                .Where(id => !currentAmenityIds.Contains(id))
                .Select(id => new RoomAmenity
                {
                    HotelRoomId = roomId,
                    HotelAmenityId = id
                })
                .ToList();

            if (amenitiesToAdd.Any())
            {
                await _db.RoomAmenities.AddRangeAsync(amenitiesToAdd);
            }

            await _db.SaveChangesAsync();

            return await GetHotelRoom(roomId);
        }

        public async Task<HotelRoomDTO> GetHotelRoomById(int roomId)
        {
            var room = await _db.HotelRooms
                .Include(x => x.HotelRoomImages)
                .Include(x => x.RoomAmenities)
                    .ThenInclude(x => x.HotelAmenity)
                .Include(x => x.RoomServices)
                    .ThenInclude(x => x.HotelService)
                .Include(x => x.ReviewRatings)
                .FirstOrDefaultAsync(x => x.Id == roomId);

            if (room == null)
            {
                return new HotelRoomDTO();
            }

            return MapRoomToDto(room);
        }

        private static HotelRoomDTO MapRoomToDto(HotelRoom room)
        {
            var amenityDtos = room.RoomAmenities?
                .Where(x => x.HotelAmenity != null && x.HotelAmenity.IsAvailable)
                .Select(x => new HotelAmenityDTO
                {
                    Id = x.HotelAmenityId,
                    Name = x.HotelAmenity.Name,
                    IconName = x.HotelAmenity.IconName,
                    Description = x.HotelAmenity.Description,
                    IsAvailable = x.HotelAmenity.IsAvailable
                })
                .OrderBy(x => x.Name)
                .ToList() ?? new List<HotelAmenityDTO>();

            return new HotelRoomDTO
            {
                Id = room.Id,
                Name = room.Name,
                RoomNumber = room.RoomNumber,
                RoomCategory = room.RoomCategory,
                MaxGuestCount = room.MaxGuestCount,
                MaxAdultCount = room.MaxAdultCount,
                MaxChildCount = room.MaxChildCount,
                BedCount = room.BedCount,
                FloorNumber = room.FloorNumber,
                MinNightlyRate = room.MinNightlyRate,
                MaxNightlyRate = room.MaxNightlyRate,
                CustomerRating = room.ReviewRatings.Any()
                    ? Math.Round(room.ReviewRatings.Average(r => r.Rating), 1)
                    : 0,
                TotalReviews = room.ReviewRatings.Count,
                RoomSize = room.RoomSize,
                Description = room.Description,
                ImageUrl = room.ImageUrl,
                IsAvailable = room.IsAvailable,
                ImageUrls = room.HotelRoomImages != null
                    ? room.HotelRoomImages
                        .Where(i => !string.IsNullOrWhiteSpace(i.RoomImageUrl))
                        .Select(i => i.RoomImageUrl!)
                        .Distinct()
                        .ToList()
                    : new List<string>(),
                AmenityIds = amenityDtos.Select(x => x.Id).ToList(),
                AmenitiesList = amenityDtos,
                ComplimentaryServices = room.RoomServices
                    .Where(rs => rs.HotelService != null && rs.ChargeType == RoomServiceChargeType.Included)
                    .Select(rs => new HotelServiceDTO
                    {
                        Id = rs.HotelServiceId,
                        Name = rs.HotelService!.Name,
                        IconName = rs.HotelService.IconName,
                        Description = rs.HotelService.Description,
                        Price = rs.HotelService.Price,
                        ServiceType = rs.HotelService.ServiceType,
                        IsAvailable = rs.HotelService.IsAvailable
                    })
                    .ToList(),
                OptionalServices = room.RoomServices
                    .Where(rs => rs.HotelService != null && rs.ChargeType == RoomServiceChargeType.PaidOptional)
                    .Select(rs => new HotelServiceDTO
                    {
                        Id = rs.HotelServiceId,
                        Name = rs.HotelService!.Name,
                        IconName = rs.HotelService.IconName,
                        Description = rs.HotelService.Description,
                        Price = rs.HotelService.Price,
                        ServiceType = rs.HotelService.ServiceType,
                        IsAvailable = rs.HotelService.IsAvailable
                    })
                    .ToList()
            };
        }

    }
}