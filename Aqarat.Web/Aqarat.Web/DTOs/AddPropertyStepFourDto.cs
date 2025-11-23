namespace Aqarat.Web.DTOs
{
    public class AddPropertyStepFourDto
    {
        public long PropertyId { get; set; }

        public List<PropertyFeatureValueDto> PropertyFeatures { get; set; }
    }

    public class PropertyFeatureValueDto
    {
        public Guid PropertyFeatureId { get; set; }
        public string Value { get; set; } = "false"; // لأننا نستخدم checkbox فالقيمة دائماً "true" إذا تم تحديدها
        public byte? PropertyFeatureType { get; set; }
        public string? PropertyFeatureName { get; set; }
        public string? PropertyFeatureUnit { get; set; }
    }

}
