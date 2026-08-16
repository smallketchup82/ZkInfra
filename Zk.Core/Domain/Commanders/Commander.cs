using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Commanders;

public sealed class Commander : Entity<Guid>
{
    // Roster Meta Definitions
    public string Name { get; private set; } = string.Empty;
    public int ProfileNumber { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId AccountId { get; private set; }
    public Guid ChassisUnlockId { get; private set; } // Cross-references the base Progression Unlock asset

    private int CommanderID { get; set; }
    private Commander() { }
}