using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Zk.Data
{
    // This should probably be deleted. Serilog should be handling log files. Logs should not be stored in a database.
    public class LogEntry
    {
        [Key]
        public int LogEntryID { get; set; }
        public TraceEventType TraceEventType { get; set; }
        public string Message { get; set; }
        public DateTime Time { get; set; }
    }
}