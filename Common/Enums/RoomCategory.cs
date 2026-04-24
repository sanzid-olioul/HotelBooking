using System.ComponentModel.DataAnnotations;

namespace Common.Enums
{
    public enum RoomCategory
    {
        [Display(Name = "Single Room")]
        Single = 1,

        [Display(Name = "Double Room")]
        Double = 2,

        [Display(Name = "Twin Room")]
        Twin = 3,

        [Display(Name = "Deluxe Room")]
        Deluxe = 4,

        [Display(Name = "Superior Room")]
        Superior = 5,

        [Display(Name = "Suite")]
        Suite = 6,

        [Display(Name = "Family Room")]
        FamilyRoom = 7,

        [Display(Name = "Executive Room")]
        Executive = 8,

        [Display(Name = "Presidential Suite")]
        PresidentialSuite = 9,

        [Display(Name = "Standard Room")]
        Standard = 10
    }
}