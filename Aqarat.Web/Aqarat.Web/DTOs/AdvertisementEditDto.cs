namespace Aqarat.Web.DTOs
{
    public class AdvertisementEditDto
    {
        public long Id { get; set; }
        public byte Position { get; set; }
        public string? ClickUrl { get; set; }
        public int DurationInDays { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public bool IsDeleted { get; set; }
    }

}
