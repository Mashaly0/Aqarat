namespace Aqarat.Web.DTOs
{
    public class CreateAdvertisementDto
    {
        public string UserId { get; set; } = string.Empty;
        public byte Position { get; set; }
        public string? ClickUrl { get; set; }
        public int DurationInDays { get; set; }
        public DateTime StartDate { get; set; }

        public IFormFile ImageFile { get; set; } = null!;

    }
}
