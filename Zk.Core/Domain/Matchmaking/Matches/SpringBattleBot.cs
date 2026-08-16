using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Matchmaking.Matches;

public sealed class SpringBattleBot : Entity<Guid>
{
    // Parent Match Boundary Link
    public Guid SpringBattleId { get; private set; }

    // Artificial Intelligence Signature Configuration
    public string BotName { get; private set; } = string.Empty;
    public string BotAI { get; private set; } = string.Empty; // e.g., "CircuitAI", "BARb"

    // Roster Placement & Results
    public int AllyNumber { get; private set; }
    public bool IsInVictoryTeam { get; private set; }

    private int SpringBattleBotID { get; set; }
    private SpringBattleBot() { }
}