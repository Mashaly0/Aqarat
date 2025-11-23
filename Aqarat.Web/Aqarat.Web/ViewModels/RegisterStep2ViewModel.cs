using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Aqarat.Web.ViewModels
{
    public class RegisterStep2ViewModel
    {
        public bool isBroker { get; set; }
        public bool isBusiness { get; set; }
        public List<CertificateInputModel> Certificates { get; set; } = new();
        public string PhoneNumber { get; set; } = null!;
        public string? UserTypeName { get; set; } // seeker / broker-individual / broker-business

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string? Email { get; set; }

        public string? ContactPhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }
        public int? CityId { get; set; }
        public int? DistrictId { get; set; }

        public string? BusinessName { get; set; }
        public string? CommercialRegistrationNumber { get; set; }

        [BindProperty, DisplayFormat(DataFormatString = "{0:0.######}", ApplyFormatInEditMode = true)]
        public double? Latitude { get; set; }
        [BindProperty, DisplayFormat(DataFormatString = "{0:0.######}", ApplyFormatInEditMode = true)]
        public double? Longitude { get; set; }
        public IFormFile? BusinessLogo { get; set; }
    }
}
