using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public BookingRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookingDTO>> GetAllBookings()
        {
            var bookings = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .Where(b => b.Status != BookingStatus.Cancelled)
                .OrderByDescending(b => b.BookedOn)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<BookingDTO?> GetBookingById(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return null;

            return _mapper.Map<BookingDTO>(booking);
        }

        public async Task<IEnumerable<BookingDTO>> GetBookingsByRoom(int roomId)
        {
            var bookings = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .Where(b => b.HotelRoomId == roomId && b.Status != BookingStatus.Cancelled)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<IEnumerable<BookingDTO>> GetBookingsByDateRange(DateTime startDate, DateTime endDate)
        {
            var bookings = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .Where(b => b.CheckInDate >= startDate && b.CheckOutDate <= endDate && 
                            b.Status != BookingStatus.Cancelled)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<IEnumerable<BookingDTO>> GetOverlappingBookings(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var bookings = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .Where(b => b.HotelRoomId == roomId &&
                            (b.Status == BookingStatus.Confirmed || 
                             b.Status == BookingStatus.CheckedIn ||
                             b.Status == BookingStatus.Pending) &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (checkIn >= checkOut)
                return false;

            var overlappingBookings = await _db.Bookings
                .Where(b => b.HotelRoomId == roomId &&
                            (b.Status == BookingStatus.Confirmed || 
                             b.Status == BookingStatus.CheckedIn ||
                             b.Status == BookingStatus.Pending) &&
                            b.CheckInDate < checkOut &&
                            b.CheckOutDate > checkIn)
                .AnyAsync();

            return !overlappingBookings;
        }

        public async Task<BookingDTO> CreateBooking(BookingDTO bookingDTO)
        {
            var room = await _db.HotelRooms.FindAsync(bookingDTO.HotelRoomId);
            if (room == null)
                throw new InvalidOperationException("Room not found.");

            if (bookingDTO.CheckInDate >= bookingDTO.CheckOutDate)
                throw new InvalidOperationException("Check-out date must be later than check-in date.");

            if (bookingDTO.NumberOfGuests <= 0 || bookingDTO.NumberOfGuests > room.MaxGuestCount)
                throw new InvalidOperationException("Number of guests is invalid for this room.");

            var isAvailable = await IsRoomAvailableAsync(bookingDTO.HotelRoomId, 
                bookingDTO.CheckInDate, bookingDTO.CheckOutDate);
            
            if (!isAvailable)
                throw new InvalidOperationException("Room is not available for the selected dates.");

            var booking = _mapper.Map<Booking>(bookingDTO);
            booking.BookedOn = DateTime.UtcNow;
            booking.Status = BookingStatus.Confirmed;
            booking.GuestName = bookingDTO.UserName;
            booking.GuestEmail = bookingDTO.UserEmail;
            booking.RoomRatePerNight = room.MinNightlyRate;

            var numberOfNights = (int)(bookingDTO.CheckOutDate - bookingDTO.CheckInDate).TotalDays;
            
            // Calculate services total from selected services
            decimal servicesTotal = 0;
            var bookingServices = new List<BookingService>();
            
            if (bookingDTO.SelectedServices?.Any() == true)
            {
                foreach (var selectedService in bookingDTO.SelectedServices.Where(s => s.Quantity > 0))
                {
                    var service = await _db.HotelServices.FindAsync(selectedService.HotelServiceId);
                    if (service != null)
                    {
                        var bookingService = new BookingService
                        {
                            HotelServiceId = selectedService.HotelServiceId,
                            Quantity = selectedService.Quantity,
                            UnitPrice = service.Price,
                            TotalPrice = service.Price * selectedService.Quantity,
                            AddedOn = DateTime.UtcNow
                        };
                        bookingServices.Add(bookingService);
                        servicesTotal += bookingService.TotalPrice;
                    }
                }
            }

            booking.BookingServices = bookingServices;
            booking.ServicesTotal = servicesTotal;
            booking.TotalPrice = (booking.RoomRatePerNight * numberOfNights) + servicesTotal;

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            var createdBooking = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .FirstAsync(b => b.Id == booking.Id);

            return _mapper.Map<BookingDTO>(createdBooking);
        }

        public async Task<BookingDTO> UpdateBooking(BookingDTO bookingDTO)
        {
            var existingBooking = await _db.Bookings
                .Include(b => b.BookingServices)
                .FirstOrDefaultAsync(b => b.Id == bookingDTO.Id);
            if (existingBooking == null)
                throw new InvalidOperationException("Booking not found.");

            var room = await _db.HotelRooms.FindAsync(bookingDTO.HotelRoomId);
            if (room == null)
                throw new InvalidOperationException("Room not found.");

            if (existingBooking.CheckInDate != bookingDTO.CheckInDate ||
                existingBooking.CheckOutDate != bookingDTO.CheckOutDate)
            {
                var isAvailable = await _db.Bookings
                    .Where(b => b.Id != bookingDTO.Id &&
                                b.HotelRoomId == bookingDTO.HotelRoomId &&
                                (b.Status == BookingStatus.Confirmed ||
                                 b.Status == BookingStatus.CheckedIn) &&
                                b.CheckInDate < bookingDTO.CheckOutDate &&
                                b.CheckOutDate > bookingDTO.CheckInDate)
                    .AnyAsync();

                if (isAvailable)
                    throw new InvalidOperationException("Room is not available for the selected dates.");
            }

            var booking = _mapper.Map(bookingDTO, existingBooking);
            booking.GuestName = bookingDTO.UserName;
            booking.GuestEmail = bookingDTO.UserEmail;
            booking.RoomRatePerNight = room.MinNightlyRate;
            booking.ServicesTotal = booking.BookingServices.Sum(x => x.TotalPrice);
            booking.TotalPrice = (booking.RoomRatePerNight * booking.NumberOfNights) + booking.ServicesTotal;

            _db.Bookings.Update(booking);
            await _db.SaveChangesAsync();

            var updatedBooking = await _db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.User)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.HotelService)
                .FirstAsync(b => b.Id == booking.Id);

            return _mapper.Map<BookingDTO>(updatedBooking);
        }

        public async Task<bool> CancelBooking(int bookingId)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);
            if (booking == null)
                return false;

            booking.Status = BookingStatus.Cancelled;
            booking.CancelledOn = DateTime.UtcNow;

            _db.Bookings.Update(booking);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<MonthlyOccupancySummary> GetMonthlyOccupancy(int roomId, int year, int month)
        {
            var room = await _db.HotelRooms.FindAsync(roomId);
            if (room == null)
                throw new InvalidOperationException("Room not found.");

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var bookings = await _db.Bookings
                .Where(b => b.HotelRoomId == roomId &&
                            b.Status != BookingStatus.Cancelled &&
                            b.CheckInDate <= endDate &&
                            b.CheckOutDate >= startDate)
                .ToListAsync();

            var totalOccupiedDays = 0;
            var totalRevenue = 0m;

            foreach (var booking in bookings)
            {
                var effectiveCheckIn = booking.CheckInDate > startDate ? booking.CheckInDate : startDate;
                var effectiveCheckOut = booking.CheckOutDate > endDate ? endDate : booking.CheckOutDate;
                
                var occupiedDays = (int)(effectiveCheckOut - effectiveCheckIn).TotalDays;
                totalOccupiedDays += occupiedDays;
                totalRevenue += booking.TotalPrice;
            }

            return new MonthlyOccupancySummary
            {
                RoomId = roomId,
                RoomName = room.Name,
                Month = month,
                Year = year,
                TotalDaysOccupied = totalOccupiedDays,
                TotalBookings = bookings.Count,
                TotalRevenue = totalRevenue
            };
        }

        public async Task<Dictionary<int, MonthlyOccupancySummary>> GetAllRoomsMonthlyOccupancy(int year, int month)
        {
            var rooms = await _db.HotelRooms.ToListAsync();
            var result = new Dictionary<int, MonthlyOccupancySummary>();

            foreach (var room in rooms)
            {
                var occupancy = await GetMonthlyOccupancy(room.Id, year, month);
                result[room.Id] = occupancy;
            }

            return result;
        }

        public async Task<bool> DeleteBooking(int bookingId)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);
            if (booking == null)
                return false;

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();

            return true;
        }
    }
}
