using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Matchmaking.Configuration;

public sealed class DynamicConfig : Entity<Guid>
{
    public int MmBanSecondsIncrease { get; private set; } = 1;
    public int MmBanSecondsMax { get; private set; } = 15;
    public int MmBanReset { get; private set; } = 60;
    public double MmStartingWidth { get; private set; } = 80.0;
    public double MmWidthGrowth { get; private set; } = 240.0;
    public double MmWidthGrowthTime { get; private set; } = 120.0;
    public double MmWidthReductionForParties { get; private set; } = 0.7;
    public double MmSizeGrowthTime { get; private set; } = 40.0;
    public double MmTeamsMinimumWinChance { get; private set; } = 0.0;
    public double Mm1v1MinimumWinChance { get; private set; } = 0.0;
    public double MmMinimumMinutesBetweenGames { get; private set; } = 5.0;
    public double MmMinimumMinutesBetweenSuggestions { get; private set; } = 600.0;

    public int MaximumBattlePlayers { get; private set; } = 32;
    public bool TimeQueueEnabled { get; private set; }

    public int MinimumPlayersForStdevBalance { get; private set; } = 32;
    public double StdevBalanceWeight { get; private set; } = 0.01;
    public double MmEloBonusMultiplier { get; private set; }

    public int MaximumStatLimitedBattlePlayers { get; private set; }
    public double MapVoteFractionOfPopularMaps { get; private set; } = 0.5;

    public int PwAttackOptionCount { get; private set; } = 6;
    public int PwAttackChargesMax { get; private set; } = 2;
    public int PwAttackChargesCooldownMinutes { get; private set; } = 60;
    public int PwAttackChargesPassiveLimit { get; private set; } = 1;
    public double PwBomberSelfIpRate { get; private set; } = 0.5;
    public double PwBomberMinimumIpFloor { get; private set; } = 5.0;
    public int PwAttackPhaseMinutes { get; private set; } = 2;
    public int PwDefendPhaseMinutes { get; private set; } = 2;

    private int Key { get; set; } = 1;

    private DynamicConfig() { }
}
