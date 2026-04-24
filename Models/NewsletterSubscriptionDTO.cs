using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class NewsletterSubscriptionDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter email address")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime SubscribedDate { get; set; }
        public DateTime? UnsubscribedDate { get; set; }
    }
}
