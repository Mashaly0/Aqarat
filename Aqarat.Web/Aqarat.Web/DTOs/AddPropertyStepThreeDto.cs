namespace Aqarat.Web.DTOs
{
    public class AddPropertyStepThreeDto
    {
        public long PropertyId { get; set; }   // ⬅️ أضف هذا السطر

        public Guid PropertyCategoryId { get; set; }
        public Guid PropertyTypeId { get; set; }

        public List<PropertyAttributeValueDto> PropertyAttributes { get; set; }

        public int? NorthBoundaryType { get; set; }
        public string? NorthBoundaryValue { get; set; }

        public int? SouthBoundaryType { get; set; }
        public string? SouthBoundaryValue { get; set; }

        public int? EastBoundaryType { get; set; }
        public string? EastBoundaryValue { get; set; }

        public int? WestBoundaryType { get; set; }
        public string? WestBoundaryValue { get; set; }
    }

    public class PropertyAttributeValueDto
    {
        public Guid PropertyAttributeId { get; set; }
        public string Value { get; set; }
        public byte? PropertyAttributeType { get; set; }
        public string? PropertyAttributeName { get; set; }
        public string? PropertyAttributeUnit { get; set; }
    }

}
