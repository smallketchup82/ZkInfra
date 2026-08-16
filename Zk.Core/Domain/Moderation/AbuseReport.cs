using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Moderation;

public sealed class AbuseReport : Entity<Guid>
{
    public AccountId TargetAccountId { get; private set; }
    public AccountId ReporterAccountId { get; private set; }
    public DateTime TimeReported { get; private set; }
    public string ReportText { get; private set; } = string.Empty;

    private int ReportID { get; set; }
    private AbuseReport() { }
}