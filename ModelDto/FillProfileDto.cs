using System.ComponentModel.DataAnnotations;
using HM_webapi_7.Validation;

namespace HM_webapi_7.ModelDto
{
    public class FillProfileDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Full name must be between 5 and 150 characters")]
        public string FullName { get; set; } = string.Empty;

        [ValidBirthDate]
        public DateOnly BirthDate { get; set; }
    }
}
