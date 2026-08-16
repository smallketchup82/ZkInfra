using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Monetization.Store;

public sealed class KudosPurchase : Entity<Guid>
{
    // Transaction Telemetry
    public DateTime Time { get; private set; }
    public int KudosValue { get; private set; } // Amount debited from wallet balance

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId AccountId { get; private set; }
    public Guid? UnlockId { get; private set; } // Links straight to the unlocked Progression asset

    private int KudosPurchaseID { get; set; }
    private KudosPurchase() { }
}