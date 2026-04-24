using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class HotelAmenityDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter amenity name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter icon class name")]
        public string IconName { get; set; } = "fa fa-star";

        public string Description { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;
    }
}