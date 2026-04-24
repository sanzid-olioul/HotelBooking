using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class TestimonialDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter client name")]
        public string ClientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter profession")]
        public string Profession { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter testimonial text")]
        public string TestimonialText { get; set; } = string.Empty;

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        public double Rating { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
