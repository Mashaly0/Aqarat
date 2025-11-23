namespace Aqarat.Web.DTOs
{
    public class LoockUpDto<T> where T : struct
    {
        public T Id { get; set; }
        public string Name { get; set; }
        public int SortOrder { get; set; }
    }
}
