namespace Aqarat.Web.DTOs
{
    public class AdvertisementStatusDto
    {
        public long Id { get; set; }
        public byte Position { get; set; } // 1 = Top, 2 = Bottom
        public string PositionName { get; set; }
        public string? ImageFileName { get; set; }
        public string? ClickUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string RemainingTime { get; set; }
    }

}
