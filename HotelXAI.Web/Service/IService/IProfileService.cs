using Models;

namespace HotelXAI.Web.Service.IService
{
    public interface IProfileService
    {
        Task<List<BookingDTO>> GetUserBookingsAsync();
        Task<List<ReviewRatingDTO>> GetUserReviewsAsync();
        Task<ReviewRatingDTO?> SaveBookingReviewAsync(int bookingId, int rating, string? comment);
    }
}
