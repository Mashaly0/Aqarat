namespace Aqarat.Web.DTOs
{
    public class PropertyMediaDto
    {
        public Guid? Id { get; set; } // Null = media not saved yet (new)
        public string FileName { get; set; }
        public byte? FileType { get; set; } // 1 = Image, 2 = Video
        public bool IsMain { get; set; }
        public int? SortOrder { get; set; }
        public bool IsDeleted { get; set; } = false; // For frontend to mark media for removal
    }
}
