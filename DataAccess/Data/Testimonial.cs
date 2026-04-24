using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class Testimonial
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Profession { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string TestimonialText { get; set; } = string.Empty;

        [Range(0, 5)]
        public double Rating { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }
    }
}
