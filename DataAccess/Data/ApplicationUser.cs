using Microsoft.AspNetCore.Identity;

namespace DataAccess.Data
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public ICollection<ReviewRating> ReviewRatings { get; set; } = new List<ReviewRating>();
    }
}