using System;

namespace NucleoAccess.Data.Models
{

    public class AccessLogs
    {
        public int LogId { get; set; }
        public string UserId { get; set; }
        public int ZoneId { get; set; }
        public DateTime Timestamp { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}
