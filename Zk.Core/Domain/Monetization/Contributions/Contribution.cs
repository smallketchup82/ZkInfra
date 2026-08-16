using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Monetization.Contributions;

public sealed class Contribution : Entity<Guid>
{
    // Chronological Timestamp
    public DateTime Time { get; private set; }

    // Payment Gateway Audit Properties
    public string PayPalTransactionId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Comment { get; private set; } = string.Empty;

    // Financial Metrics & Exchange Values
    public string OriginalCurrency { get; private set; } = string.Empty; // e.g., "USD", "CAD"
    public double? OriginalAmount { get; private set; }
    public double? Euros { get; private set; }
    public double? EurosNet { get; private set; }
    public int KudosValue { get; private set; } // Raw premium currency granted from this exchange

    // Transaction Line-Item Categorization
    public string ItemName { get; private set; } = string.Empty;
    public string ItemCode { get; private set; } = string.Empty;
    public string RedeemCode { get; private set; } = string.Empty;
    public bool IsSpringContribution { get; private set; }
    public int? PackId { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId? AccountId { get; private set; }
    public AccountId? ManuallyAddedAccountId { get; private set; }
    public Guid? ContributionJarId { get; private set; }

    private int ContributionID { get; set; }
    private Contribution() { }
}