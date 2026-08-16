using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class MissionScore : Entity<Guid>
{
    private int MissionID { get; set; }
    private int AccountID { get; set; }

    public Guid MissionId { get; private set; }
    public AccountId AccountId { get; private set; }
    public int Score { get; private set; }
    public DateTime Time { get; private set; }
    public int MissionRevision { get; private set; }
    public int GameSeconds { get; private set; }

    public MissionScore(Guid id, Guid missionId, AccountId accountId, int score, DateTime time, int missionRevision, int gameSeconds) : base(id)
    {
        MissionId = missionId;
        AccountId = accountId;
        Score = score;
        Time = time;
        MissionRevision = missionRevision;
        GameSeconds = gameSeconds;
    }

    private MissionScore() { } // For EF Core
}