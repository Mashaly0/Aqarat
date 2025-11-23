using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "الاسم الأول مطلوب")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "الاسم الأخير مطلوب")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب")]
        [RegularExpression(@"^05[0-9]{8}$", ErrorMessage = "رقم الجوال غير صحيح")]
        public string PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public string Password { get; set; }

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "كلمة المرور غير متطابقة")]
        public string ConfirmPassword { get; set; }

        public string? ReferrerAqaratUniqueId { get; set; }

        [Required(ErrorMessage = "نوع العضوية مطلوب")]
        public string MembershipType { get; set; }

        [Display(Name = "نوع الوسيط العقاري")]
        public string? BrokerSubtype { get; set; }


        [Range(typeof(bool), "true", "true", ErrorMessage = "يجب الموافقة على الشروط")]
        public bool TermsAccepted { get; set; }
    }

}
