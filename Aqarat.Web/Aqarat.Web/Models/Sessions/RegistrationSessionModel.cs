namespace Aqarat.Web.Models.Sessions
{
    public class RegistrationSessionModel
    {
        // المرحلة 1
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ReferrerAqaratUniqueId { get; set; }
        public Guid? UserTypeId { get; set; }
        public string? UserTypeName { get; set; }

        // المرحلة 2
        public string? ContactPhoneNumber { get; set; }
        public string? WhatsAppNumber { get; set; }
        public int? CityId { get; set; }
        public int? DistrictId { get; set; }

        // المرحلة 3
        public string? BusinessName { get; set; }
        public string? CommercialRegistrationNumber { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

    }


}
