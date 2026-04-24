using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class HotelServiceDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Service name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string IconName { get; set; } = "fa fa-concierge-bell";

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]
        public string ServiceType { get; set; } = "Optional";

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public List<int> RoomIds { get; set; } = new List<int>();
        public List<RoomServiceDTO> RoomServices { get; set; } = new List<RoomServiceDTO>();
    }
}
