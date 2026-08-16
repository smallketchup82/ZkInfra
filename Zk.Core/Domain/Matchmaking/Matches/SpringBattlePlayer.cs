using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Matchmaking.Matches;

public sealed class SpringBattlePlayer : Entity<Guid>
{
    // Parent Context Connections (Primitive Identifiers Only)
    public Guid SpringBattleId { get; private set; }
    public AccountId AccountId { get; private set; }

    // Participant Core Meta & Roster Placement
    public bool IsSpectator { get; private set; }
    public bool IsInVictoryTeam { get; private set; }
    public int AllyNumber { get; private set; } // Tracks team assignment index
    public int? LoseTime { get; private set; }   // Tracks timestamp of defeat if applicable

    // Post-Game Transactional Metrics
    public float? EloChange { get; private set; }
    public int? XpChange { get; private set; }
    public int? InfluenceChange { get; private set; } // Tracks metagame resource rewards

    private SpringBattlePlayer() { }
}