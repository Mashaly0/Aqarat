namespace Aqarat.Web.ViewModels
{
    public class RegisterStep3ViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public List<CertificateInputModel> Certificates { get; set; } = new();
    }

    public class CertificateInputModel
    {
        public Guid LicenseId { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string LicenseName { get; set; } = string.Empty;
        public IFormFile? Document { get; set; }
    }
}