using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Matchmaking.Configuration;

public sealed class GameMode : Entity<Guid>
{
    // Mode Metadata & Configuration Identification
    public string ShortName { get; private set; } = string.Empty; // Unique key descriptor
    public string DisplayName { get; private set; } = string.Empty;
    public bool IsFeatured { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Keys Only)
    public AccountId MaintainerAccountId { get; private set; }
    public Guid? ForumThreadId { get; private set; } // Cross-references Community domain

    // Change Audit Timestamps
    public DateTime Created { get; private set; }
    public DateTime LastModified { get; private set; }

    // Dynamic Engine Parameters
    public string GameModeJson { get; private set; } = string.Empty; // Holds custom rule scripts/options

    private int GameModeID { get; set; }
    private GameMode() { }
}