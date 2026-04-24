using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class HotelServiceRepository : IHotelServiceRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public HotelServiceRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HotelServiceDTO>> GetAllServices()
        {
            var services = await _db.HotelServices
                .OrderBy(x => x.Name)
                .ToListAsync();
            return _mapper.Map<IEnumerable<HotelServiceDTO>>(services);
        }

        public async Task<HotelServiceDTO> GetServiceById(int serviceId)
        {
            var service = await _db.HotelServices
                .Include(s => s.RoomServices)
                .FirstOrDefaultAsync(x => x.Id == serviceId);

            if (service == null)
            {
                return new HotelServiceDTO();
            }

            return _mapper.Map<HotelServiceDTO>(service);
        }

        public async Task<IEnumerable<HotelServiceDTO>> GetAvailableServices()
        {
            var services = await _db.HotelServices
                .Where(x => x.IsAvailable)
                .OrderBy(x => x.Name)
                .ToListAsync();
            return _mapper.Map<IEnumerable<HotelServiceDTO>>(services);
        }

        public async Task<HotelServiceDTO> CreateService(HotelServiceDTO serviceDTO)
        {
            var service = _mapper.Map<HotelService>(serviceDTO);
            service.IconName = string.IsNullOrWhiteSpace(service.IconName) ? "fa fa-concierge-bell" : service.IconName.Trim();
            service.CreatedDate = DateTime.UtcNow;
            service.CreatedBy = string.Empty;

            var addedService = await _db.HotelServices.AddAsync(service);
            await _db.SaveChangesAsync();

            return _mapper.Map<HotelServiceDTO>(addedService.Entity);
        }

        public async Task<HotelServiceDTO> UpdateService(int serviceId, HotelServiceDTO serviceDTO)
        {
            var serviceFromDb = await _db.HotelServices.FirstOrDefaultAsync(x => x.Id == serviceId);

            if (serviceFromDb == null)
            {
                return new HotelServiceDTO();
            }

            serviceFromDb.Name = serviceDTO.Name;
            serviceFromDb.IconName = string.IsNullOrWhiteSpace(serviceDTO.IconName) ? "fa fa-concierge-bell" : serviceDTO.IconName.Trim();
            serviceFromDb.Description = serviceDTO.Description;
            serviceFromDb.Price = serviceDTO.Price;
            serviceFromDb.ServiceType = serviceDTO.ServiceType;
            serviceFromDb.IsAvailable = serviceDTO.IsAvailable;
            serviceFromDb.UpdatedDate = DateTime.UtcNow;
            serviceFromDb.UpdatedBy = string.Empty;

            _db.HotelServices.Update(serviceFromDb);
            await _db.SaveChangesAsync();

            return _mapper.Map<HotelServiceDTO>(serviceFromDb);
        }

        public async Task<int> DeleteService(int serviceId)
        {
            var service = await _db.HotelServices.FirstOrDefaultAsync(x => x.Id == serviceId);

            if (service == null)
            {
                return 0;
            }

            var roomServices = await _db.RoomServices.Where(rs => rs.HotelServiceId == serviceId).ToListAsync();
            _db.RoomServices.RemoveRange(roomServices);

            var bookingServices = await _db.BookingServices.Where(bs => bs.HotelServiceId == serviceId).ToListAsync();

            var affectedBookingIds = bookingServices
                .Select(bs => bs.BookingId)
                .Distinct()
                .ToList();

            _db.BookingServices.RemoveRange(bookingServices);

            _db.HotelServices.Remove(service);
            await _db.SaveChangesAsync();

            await RecalculateBookingTotals(affectedBookingIds);

            return 1;
        }

        public async Task<bool> IsServiceNameUnique(string name, int serviceId = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var query = _db.HotelServices.Where(x => x.Name.ToLower() == name.ToLower());

            if (serviceId != 0)
            {
                query = query.Where(x => x.Id != serviceId);
            }

            var count = await query.CountAsync();
            return count == 0;
        }

        public async Task<IEnumerable<RoomServiceDTO>> GetServicesByRoomId(int roomId)
        {
            var roomServices = await _db.RoomServices
                .Where(rs => rs.HotelRoomId == roomId)
                .Include(rs => rs.HotelService)
                .ToListAsync();

            return _mapper.Map<IEnumerable<RoomServiceDTO>>(roomServices);
        }

        public async Task<IEnumerable<HotelServiceDTO>> GetComplimentaryServicesByRoomId(int roomId)
        {
            var services = await _db.RoomServices
                .Where(rs => rs.HotelRoomId == roomId && rs.ChargeType == RoomServiceChargeType.Included)
                .Include(rs => rs.HotelService)
                .Select(rs => rs.HotelService)
                .Where(s => s != null && s.IsAvailable)
                .ToListAsync();

            return _mapper.Map<IEnumerable<HotelServiceDTO>>(services);
        }

        public async Task<IEnumerable<HotelServiceDTO>> GetOptionalServicesByRoomId(int roomId)
        {
            var services = await _db.RoomServices
                .Where(rs => rs.HotelRoomId == roomId && rs.ChargeType == RoomServiceChargeType.PaidOptional)
                .Include(rs => rs.HotelService)
                .Select(rs => rs.HotelService)
                .Where(s => s != null && s.IsAvailable)
                .ToListAsync();

            return _mapper.Map<IEnumerable<HotelServiceDTO>>(services);
        }

        public async Task<RoomServiceDTO> AddServiceToRoom(int roomId, int serviceId, string availability)
        {
            var room = await _db.HotelRooms.FindAsync(roomId);
            if (room == null)
                return new RoomServiceDTO();

            var service = await _db.HotelServices.FindAsync(serviceId);
            if (service == null)
                return new RoomServiceDTO();

            var existing = await _db.RoomServices
                .FirstOrDefaultAsync(rs => rs.HotelRoomId == roomId && rs.HotelServiceId == serviceId);

            if (existing != null)
            {
                existing.ChargeType = string.Equals(availability, "Complimentary", StringComparison.OrdinalIgnoreCase)
                    ? RoomServiceChargeType.Included
                    : RoomServiceChargeType.PaidOptional;
                _db.RoomServices.Update(existing);
            }
            else
            {
                var roomService = new RoomService
                {
                    HotelRoomId = roomId,
                    HotelServiceId = serviceId,
                    ChargeType = string.Equals(availability, "Complimentary", StringComparison.OrdinalIgnoreCase)
                        ? RoomServiceChargeType.Included
                        : RoomServiceChargeType.PaidOptional,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = string.Empty
                };
                await _db.RoomServices.AddAsync(roomService);
            }

            await _db.SaveChangesAsync();

            var result = await _db.RoomServices
                .Include(rs => rs.HotelService)
                .FirstOrDefaultAsync(rs => rs.HotelRoomId == roomId && rs.HotelServiceId == serviceId);

            return _mapper.Map<RoomServiceDTO>(result);
        }

        public async Task RemoveServiceFromRoom(int roomId, int serviceId)
        {
            var roomService = await _db.RoomServices
                .FirstOrDefaultAsync(rs => rs.HotelRoomId == roomId && rs.HotelServiceId == serviceId);

            if (roomService != null)
            {
                _db.RoomServices.Remove(roomService);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BookingServiceDTO>> GetServicesByBookingId(int bookingId)
        {
            var bookingServices = await _db.BookingServices
                .Where(bs => bs.BookingId == bookingId)
                .Include(bs => bs.HotelService)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingServiceDTO>>(bookingServices);
        }

        public async Task<BookingServiceDTO> AddServiceToBooking(int bookingId, int serviceId, int quantity = 1, string? notes = null)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);
            if (booking == null)
                return new BookingServiceDTO();

            var service = await _db.HotelServices.FindAsync(serviceId);
            if (service == null)
                return new BookingServiceDTO();

            var existing = await _db.BookingServices
                .FirstOrDefaultAsync(bs => bs.BookingId == bookingId && bs.HotelServiceId == serviceId);

            if (existing != null)
            {
                existing.Quantity = quantity;
                existing.UnitPrice = service.Price;
                existing.TotalPrice = service.Price * quantity;
                existing.Notes = notes;
                _db.BookingServices.Update(existing);
            }
            else
            {
                var bookingService = new BookingService
                {
                    BookingId = bookingId,
                    HotelServiceId = serviceId,
                    Quantity = quantity,
                    UnitPrice = service.Price,
                    TotalPrice = service.Price * quantity,
                    Notes = notes,
                    AddedOn = DateTime.UtcNow
                };
                await _db.BookingServices.AddAsync(bookingService);
            }

            await _db.SaveChangesAsync();

            await RecalculateBookingTotals(new List<int> { bookingId });

            var result = await _db.BookingServices
                .Include(bs => bs.HotelService)
                .FirstOrDefaultAsync(bs => bs.BookingId == bookingId && bs.HotelServiceId == serviceId);

            return _mapper.Map<BookingServiceDTO>(result);
        }

        public async Task RemoveServiceFromBooking(int bookingId, int serviceId)
        {
            var bookingService = await _db.BookingServices
                .FirstOrDefaultAsync(bs => bs.BookingId == bookingId && bs.HotelServiceId == serviceId);

            if (bookingService != null)
            {
                _db.BookingServices.Remove(bookingService);
                await _db.SaveChangesAsync();
                await RecalculateBookingTotals(new List<int> { bookingId });
            }
        }

        public async Task<decimal> GetBookingServicesCost(int bookingId)
        {
            var totalCost = await _db.BookingServices
                .Where(bs => bs.BookingId == bookingId)
                .SumAsync(bs => bs.TotalPrice);

            return totalCost;
        }

        private async Task RecalculateBookingTotals(IEnumerable<int> bookingIds)
        {
            var ids = bookingIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return;
            }

            var bookings = await _db.Bookings
                .Include(b => b.BookingServices)
                .Where(b => ids.Contains(b.Id))
                .ToListAsync();

            foreach (var booking in bookings)
            {
                booking.ServicesTotal = booking.BookingServices.Sum(bs => bs.TotalPrice);
                booking.TotalPrice = (booking.RoomRatePerNight * booking.NumberOfNights) + booking.ServicesTotal;
            }

            await _db.SaveChangesAsync();
        }
    }
}
