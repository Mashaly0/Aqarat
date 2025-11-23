using Aqarat.Web.DTOs;

namespace Aqarat.Web.ViewModels
{
    public class PropertyFilterViewModel
    {
        public string? UserId { get; set; }
        public int? Purpose { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? PropertyTypeId { get; set; }
        public int? MinRentPrice { get; set; }
        public int? MaxRentPrice { get; set; }
        public int? MinSalePrice { get; set; }
        public int? MaxSalePrice { get; set; }
        public int? MinArea { get; set; }
        public int? MaxArea { get; set; }
        public int? MinRooms { get; set; }
        public int? MaxRooms { get; set; }
        public int? MinBathrooms { get; set; }
        public int? MaxBathrooms { get; set; }
        public int? CityId { get; set; }
        public int? DistrictId { get; set; }
        public List<PropertyLiteDto> Properties { get; set; } = new();

    }

}
