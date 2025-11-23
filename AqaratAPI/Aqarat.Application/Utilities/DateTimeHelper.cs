using System;

namespace Aqarat.Application.Utilities
{
    public static class DateTimeHelper
    {
        private const string SaudiTimeZoneId = "Arab Standard Time";

        public static DateTime ConvertSaudiToUtc(DateTime saudiTime)
        {
            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
            return TimeZoneInfo.ConvertTimeToUtc(saudiTime, saTimeZone);
        }

        public static DateTime? ConvertSaudiToUtc(DateTime? saudiTime)
        {
            if (!saudiTime.HasValue)
                return null;

            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
            return TimeZoneInfo.ConvertTimeToUtc(saudiTime.Value, saTimeZone);
        }

        public static DateTime ConvertUtcToSaudi(DateTime utcTime)
        {
            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, saTimeZone);
        }

        public static DateTime? ConvertUtcToSaudi(DateTime? utcTime)
        {
            if (!utcTime.HasValue)
                return null;

            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime.Value, saTimeZone);
        }

        public static DateTime NowUtc()
        {
            return DateTime.UtcNow;
        }

        public static DateTime NowSaudi()
        {
            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById(SaudiTimeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);
        }
    }
}