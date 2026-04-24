using System;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class SiteSettings
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string SiteName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(500)]
        public string? FacebookUrl { get; set; }

        [StringLength(500)]
        public string? TwitterUrl { get; set; }

        [StringLength(500)]
        public string? LinkedInUrl { get; set; }

        [StringLength(500)]
        public string? InstagramUrl { get; set; }

        [StringLength(500)]
        public string? YouTubeUrl { get; set; }

        [StringLength(500)]
        public string? Logo { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }
    }
}
