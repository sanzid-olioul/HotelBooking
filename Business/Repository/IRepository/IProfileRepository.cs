using Models;

namespace Business.Repository.IRepository
{
    public interface IProfileRepository
    {
        Task<List<BookingDTO>> GetUserBookingsAsync(string userId);
        Task<List<ReviewRatingDTO>> GetUserReviewsAsync(string userId);
        Task<ReviewRatingDTO?> SaveBookingReviewAsync(string userId, int bookingId, int rating, string? comment);
    }
}