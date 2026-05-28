using System.ComponentModel.DataAnnotations;

namespace Zk.Data.Ef
{
    /// <summary>
    /// Database object for an abuse report
    /// </summary>
    public sealed class AbuseReport
    {
        public int ReportID { get; set; }

        public int AccountID { get; set; }

        public int ReporterAccountID { get; set; }

        public DateTime Time { get; set; }

        [Required]
        public string Text { get; set; }

        public Account.Account AccountByAccountID { get; set; }

        public Account.Account AccountByReporterAccountID { get; set; }
    }
}
