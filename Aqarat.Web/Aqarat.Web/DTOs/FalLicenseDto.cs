namespace Aqarat.Web.DTOs
{
    public class FalLicenseDto
    {
        public Guid LicenseId { get; set; }
        public string LicenseName { get; set; }  // فقط هذا يكفي
        public int SortOrder { get; set; }
    }
}