namespace Aqarat.Web.Helpers
{
    public static class DateTimeExtensions
    {
        public static DateTime ToSaudiTime(this DateTime utcDateTime)
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, tz);
        }
    }

}
