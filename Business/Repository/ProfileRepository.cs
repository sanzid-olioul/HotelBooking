using AutoMapper;
using Business.Repository.IRepository;
using DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Business.Repository
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
        private readonly IMapper _mapper;

        public ProfileRepository(IDbContextFactory<ApplicationDbContext> dbContextFactory, IMapper mapper)
        {
            _dbContextFactory = dbContextFactory;
            _mapper = mapper;
        }

        public async Task<List<BookingDTO>> GetUserBookingsAsync(string userId)
        {
            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var bookings = await db.Bookings
                .Include(b => b.HotelRoom)
                .Include(b => b.BookingServices).ThenInclude(bs => bs.HotelService)
                .Where(b => b.UserId == userId && b.Status != BookingStatus.Cancelled)
                .OrderByDescending(b => b.BookedOn)
                .ToListAsync();
            return _mapper.Map<List<BookingDTO>>(bookings);
        }

        public async Task<List<ReviewRatingDTO>> GetUserReviewsAsync(string userId)
        {
            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var reviews = await db.ReviewRatings
                .Include(r => r.HotelRoom)
                .Include(r => r.Booking)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReviewedOn)
                .ToListAsync();
            return _mapper.Map<List<ReviewRatingDTO>>(reviews);
        }

        public async Task<ReviewRatingDTO?> SaveBookingReviewAsync(string userId, int bookingId, int rating, string? comment)
        {
            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var booking = await db.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null)
            {
                return null;
            }

            var review = await db.ReviewRatings
                .FirstOrDefaultAsync(r => r.BookingId == bookingId && r.UserId == userId);

            if (review == null)
            {
                review = new ReviewRating
                {
                    BookingId = bookingId,
                    HotelRoomId = booking.HotelRoomId,
                    UserId = userId,
                    Rating = rating,
                    Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                    ReviewedOn = DateTime.UtcNow
                };

                db.ReviewRatings.Add(review);
            }
            else
            {
                review.Rating = rating;
                review.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
                review.ReviewedOn = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();

            return _mapper.Map<ReviewRatingDTO>(review);
        }
    }
}
