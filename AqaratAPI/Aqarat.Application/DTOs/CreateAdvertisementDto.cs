using Microsoft.AspNetCore.Http;
using System;

namespace Aqarat.Application.DTOs
{
    public class CreateAdvertisementDto
    {
        public string UserId { get; set; }
        public byte Position { get; set; }
        public string? ClickUrl { get; set; }
        public int DurationInDays { get; set; }
        public DateTime StartDate { get; set; }
    }
}