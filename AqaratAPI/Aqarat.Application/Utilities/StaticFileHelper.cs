using System;
using System.Collections.Generic;
using System.IO;

namespace Aqarat.Application.Utilities
{
    public static class StaticFileHelper
    {
        private static readonly Dictionary<string, string> MimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".gif", "image/gif" },
            { ".webp", "image/webp" },
            { ".mp4", "video/mp4" },
            { ".mov", "video/quicktime" },
            { ".avi", "video/x-msvideo" },
            { ".mkv", "video/x-matroska" }
        };

        public static string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath)?.ToLower();
            if (string.IsNullOrEmpty(extension)) return "application/octet-stream";
            return MimeTypes.TryGetValue(extension, out var mimeType) ? mimeType : "application/octet-stream";
        }

        public static bool IsAllowedFileType(string filePath)
        {
            var extension = Path.GetExtension(filePath)?.ToLower();
            return !string.IsNullOrEmpty(extension) && MimeTypes.ContainsKey(extension);
        }
    }
}