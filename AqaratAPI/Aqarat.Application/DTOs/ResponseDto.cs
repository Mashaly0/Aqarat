namespace Aqarat.Application.DTOs
{
    public class ResponseDto<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int? StatusCode { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public T? Data { get; set; }
    }
}
