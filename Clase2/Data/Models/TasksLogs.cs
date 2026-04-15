using System;

namespace NucleoAccess.Data.Models
{
    public class TasksLogs
    {
        public int TaskLogsId { get; set; }
        public int TaskId { get; set; }
        public string UserId { get; set; }
        public int DosimeterId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal AbsorbedDose { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}
