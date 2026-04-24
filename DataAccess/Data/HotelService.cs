using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Data
{
    public class HotelService
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string IconName { get; set; } = "fa fa-concierge-bell";

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string ServiceType { get; set; } = "Optional";

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? UpdatedDate { get; set; }

        [StringLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;

        public ICollection<RoomService> RoomServices { get; set; } = new List<RoomService>();
        public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    }
}
