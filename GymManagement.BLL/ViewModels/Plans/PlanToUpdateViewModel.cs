using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels.Plans
{
    public class PlanToUpdateViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Name can only contain English letters, numbers, and spaces")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description Is Required")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price Is Required")]
        [Range(typeof(decimal), "1", "99999999", ErrorMessage = "Price must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration Is Required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int Duration { get; set; }
    }
}