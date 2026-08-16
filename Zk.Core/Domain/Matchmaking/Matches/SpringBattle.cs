using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Matchmaking.Matches;

public sealed class SpringBattle : Entity<Guid>
{
    // Match Identity & Telemetry
    public string EngineGameId { get; private set; } = string.Empty;
    public string EngineVersion { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string ReplayFileName { get; private set; } = string.Empty;
    public DateTime StartTime { get; private set; }
    public int Duration { get; private set; } // Tracked strictly in seconds

    // Context & Mode Discriminators
    public AutohostMode Mode { get; private set; } = AutohostMode.None;
    public RatingCategoryFlags ApplicableRatings { get; private set; }
    public bool IsMatchMaker { get; private set; }
    public bool IsMission { get; private set; }
    public bool HasBots { get; private set; }
    public int PlayerCount { get; private set; }
    public int? MaximumRankPresent { get; private set; }

    // External Content Library Asset Keys
    public Guid MapResourceId { get; private set; }
    public Guid ModResourceId { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId? HostAccountId { get; private set; }
    public Guid? ForumThreadId { get; private set; }

    // Progression Ledger State Checkpoints
    public bool IsEloProcessed { get; private set; }
    public int? WinnerTeamXpChange { get; private set; }
    public int? LoserTeamXpChange { get; private set; }

    private int SpringBattleID { get; set; }
    private SpringBattle() { }
}