using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.ViewModels
{
    public class LoginViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "PhoneRequired")]
        [RegularExpression(@"^05\d{8}$", ErrorMessage = "InvalidPhoneFormat")]
        public string PhoneNumber { get; set; }

        public string? Password { get; set; }

        public bool RequirePassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var localizer = (IStringLocalizer)validationContext
                .GetService(typeof(IStringLocalizer<SharedResources>))!;

            if (RequirePassword && string.IsNullOrWhiteSpace(Password))
            {
                yield return new ValidationResult(
                    localizer["PasswordRequired"], new[] { nameof(Password) });
            }
        }
    }
}