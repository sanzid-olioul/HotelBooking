using Business.Repository.IRepository;
using Microsoft.AspNetCore.Components.Authorization;
using Models;
using System.Security.Claims;
using HotelXAI.Web.Service.IService;

namespace HotelXAI.Web.Service
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;
        private readonly AuthenticationStateProvider _authProvider;

        public ProfileService(IProfileRepository profileRepository, AuthenticationStateProvider authProvider)
        {
            _profileRepository = profileRepository;
            _authProvider = authProvider;
        }

        private async Task<string?> GetCurrentUserIdAsync()
        {
            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            return user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<List<BookingDTO>> GetUserBookingsAsync()
        {
            var userId = await GetCurrentUserIdAsync();
            if (string.IsNullOrEmpty(userId)) return new List<BookingDTO>();
            return await _profileRepository.GetUserBookingsAsync(userId);
        }

        public async Task<List<ReviewRatingDTO>> GetUserReviewsAsync()
        {
            var userId = await GetCurrentUserIdAsync();
            if (string.IsNullOrEmpty(userId)) return new List<ReviewRatingDTO>();
            return await _profileRepository.GetUserReviewsAsync(userId);
        }

        public async Task<ReviewRatingDTO?> SaveBookingReviewAsync(int bookingId, int rating, string? comment)
        {
            var userId = await GetCurrentUserIdAsync();
            if (string.IsNullOrEmpty(userId)) return null;
            return await _profileRepository.SaveBookingReviewAsync(userId, bookingId, rating, comment);
        }
    }
}
