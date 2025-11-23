using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aqarat.Application.DTOs
{
    // ------------------ Step Two: Category, Type, Attributes, Boundaries ------------------
    public class CreatePropertyStepTwoDto
    {
        /// <summary>
        /// The existing PropertyId (from step one)
        /// </summary>
        [Required(ErrorMessage = "PropertyId is required.")]
        public long PropertyId { get; set; }

        [Required(ErrorMessage = "Property category is required.")]
        public Guid PropertyCategoryId { get; set; }

        [Required(ErrorMessage = "Property type is required.")]
        public Guid PropertyTypeId { get; set; }

        /// <summary>
        /// Dynamic attributes for the property.
        /// </summary>
        public List<PropertyAttributeValueDto> PropertyAttributes { get; set; } = new List<PropertyAttributeValueDto>();

        /// <summary>
        /// Boundaries for each side (North, South, East, West)
        /// </summary>
        public byte? NorthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? NorthBoundaryValue { get; set; }

        public byte? SouthBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? SouthBoundaryValue { get; set; }

        public byte? EastBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? EastBoundaryValue { get; set; }

        public byte? WestBoundaryType { get; set; }  // 1=Street, 2=Plot
        public string? WestBoundaryValue { get; set; }

    }

    public class PropertyAttributeValueDto
    {
        [Required(ErrorMessage = "Attribute ID is required.")]
        public Guid PropertyAttributeId { get; set; }
        //public string? AttributeName { get; set; }

        [Required(ErrorMessage = "Value is required.")]
        public string Value { get; set; }
        public byte? PropertyAttributeType { get; set; }
        public string? PropertyAttributeName { get; set; }
        public string? PropertyAttributeUnit { get; set; }

    }


}
