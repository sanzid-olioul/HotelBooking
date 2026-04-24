using Models;
using Business.Repository.IRepository;
using HotelXAI.Web.Service.IService;

namespace HotelXAI.Web.Service
{
    public class HotelApplicationService : IHotelApplicationService
    {
        private readonly IHotelRoomRepository _roomRepository;
        private readonly IHotelImagesRepository _imagesRepository;
        private readonly IHotelAmenityRepository _amenityRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly BlazorStateService _stateService;

        public HotelApplicationService(
            IHotelRoomRepository roomRepository,
            IHotelImagesRepository imagesRepository,
            IHotelAmenityRepository amenityRepository,
            IBookingRepository bookingRepository,
            BlazorStateService stateService)
        {
            _roomRepository = roomRepository;
            _imagesRepository = imagesRepository;
            _amenityRepository = amenityRepository;
            _bookingRepository = bookingRepository;
            _stateService = stateService;
        }

        public async Task<List<HotelRoomDTO>> GetAvailableRoomsAsync()
        {
            var rooms = await _roomRepository.GetAllHotelRooms();
            var availableRooms = rooms.Where(r => r.IsAvailable).ToList();

            _stateService.CacheRooms(availableRooms);
            return availableRooms;
        }

        public async Task<HotelRoomDTO?> GetRoomDetailsAsync(int roomId)
        {
            var room = await _roomRepository.GetHotelRoom(roomId);
            return room.Id > 0 ? room : null;
        }

        public async Task<HotelRoomDTO?> CreateRoomAsync(HotelRoomDTO roomDTO, List<int>? amenityIds = null)
        {
            roomDTO.AmenityIds = amenityIds ?? roomDTO.AmenityIds;
            return await _roomRepository.CreateHotelRoom(roomDTO);
        }

        public async Task<HotelRoomDTO?> UpdateRoomAsync(int roomId, HotelRoomDTO roomDTO)
        {
            return await _roomRepository.UpdateHotelRoom(roomId, roomDTO);
        }

        public async Task<int> DeleteRoomAsync(int roomId)
        {
            return await _roomRepository.DeleteHotelRoom(roomId);
        }

        public async Task<List<HotelRoomDTO>> SearchRoomsAsync(
            decimal? maxPrice = null,
            int? occupancy = null,
            double? minRating = null,
            string? roomType = null,
            List<int>? amenityIds = null)
        {
            var rooms = await _roomRepository.GetAllHotelRooms();

            var filtered = rooms.Where(r =>
                r.IsAvailable &&
                (!maxPrice.HasValue || r.PricePerNight <= maxPrice.Value) &&
                (!occupancy.HasValue || r.Occupancy >= occupancy.Value) &&
                (!minRating.HasValue || r.CustomerRating >= minRating.Value) &&
                (string.IsNullOrEmpty(roomType) || r.RoomType == roomType) &&
                (amenityIds == null || amenityIds.Count == 0 || amenityIds.All(id => r.AmenityIds.Contains(id))))
                .ToList();

            _stateService.CacheFilterResults("search_results", filtered.Cast<object>().ToList());
            return filtered;
        }

        public async Task<List<HotelAmenityDTO>> GetAllAmenitiesAsync()
        {
            var amenities = await _amenityRepository.GetAllHotelAmenities();
            var amenityList = amenities.ToList();
            _stateService.CacheAmenities(amenityList);
            return amenityList;
        }

        public async Task<List<string>> GetRoomTypesAsync()
        {
            var rooms = await _roomRepository.GetAllHotelRooms();
            return rooms
                .Select(r => r.RoomType)
                .Distinct()
                .OrderBy(rt => rt)
                .ToList();
        }

        public async Task<(decimal min, decimal max)> GetPriceRangeAsync()
        {
            var rooms = await _roomRepository.GetAllHotelRooms();
            if (!rooms.Any())
                return (0, 0);

            return (rooms.Min(r => r.PricePerNight), rooms.Max(r => r.PricePerNight));
        }

        public async Task<List<HotelRoomDTO>> SearchRoomsByDateAsync(
            DateTime checkInDate,
            DateTime checkOutDate,
            decimal? maxPrice = null,
            int? occupancy = null,
            double? minRating = null,
            string? roomType = null,
            List<int>? amenityIds = null)
        {
            var rooms = await _roomRepository.GetAllHotelRooms();
            var availableRooms = new List<HotelRoomDTO>();

            foreach (var room in rooms)
            {
                if (!room.IsAvailable ||
                    (maxPrice.HasValue && room.PricePerNight > maxPrice.Value) ||
                    (occupancy.HasValue && room.Occupancy < occupancy.Value) ||
                    (minRating.HasValue && room.CustomerRating < minRating.Value) ||
                    (!string.IsNullOrEmpty(roomType) && room.RoomType != roomType) ||
                    (amenityIds != null && amenityIds.Count > 0 && !amenityIds.All(id => room.AmenityIds.Contains(id))))
                {
                    continue;
                }

                bool isAvailable = await _bookingRepository.IsRoomAvailableAsync(room.Id, checkInDate, checkOutDate);
                if (isAvailable)
                {
                    availableRooms.Add(room);
                }
            }

            return availableRooms;
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            return await _bookingRepository.IsRoomAvailableAsync(roomId, checkInDate, checkOutDate);
        }
    }
}
