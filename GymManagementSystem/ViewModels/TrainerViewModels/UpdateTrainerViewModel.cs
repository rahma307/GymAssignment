using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is Required")]
        [StringLength(100, ErrorMessage = "Email at max is 100 Chars")]
        [EmailAddress(ErrorMessage = "Wrong Email Format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is Required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be Egyptian")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Specialty is Required")]
        [EnumDataType(typeof(Specialties))]
        [Display(Name = "Specialty")]
        public Specialties Specialties { get; set; }

        [Required(ErrorMessage = "Hire Date is Required")]
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime HireDate { get; set; }

        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number Must be in valid Range[1-9000]")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City must be letters or spaces only")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 200")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street must be letters or spaces only")]
        public string Street { get; set; } = default!;
    }
}
