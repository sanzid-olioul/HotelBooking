using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class NewsletterSubscription
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime SubscribedDate { get; set; }

        public DateTime? UnsubscribedDate { get; set; }
    }
}
