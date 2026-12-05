using System.ComponentModel.DataAnnotations;

namespace HM_webapi_7.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
    public class ValidBirthDateAttribute : ValidationAttribute
    {
        public ValidBirthDateAttribute() : base("The {0} field must be a valid date of birth.")
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is not DateOnly date)
            {
                return false;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            return date >= new DateOnly(1900, 1, 1) && date <= today;
        }
    }
}
