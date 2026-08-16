using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Monetization.Contributions;

public sealed class ContributionJar : Entity<Guid>
{
    // Jar Meta & Specifications
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    // Financial Target Boundaries
    public double TargetGrossEuros { get; private set; }
    public bool IsDefault { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId GuarantorAccountId { get; private set; } // Financial controller or trusted sponsor

    private int ContributionJarID { get; set; }
    private ContributionJar() { }
}