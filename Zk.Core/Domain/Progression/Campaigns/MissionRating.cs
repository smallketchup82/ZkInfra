using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class MissionRating : Entity<Guid>
{
    private int RatingID { get; set; }
    private int AccountID { get; set; }
    private int? MissionID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid MissionId { get; private set; }
    public int? RatingValue { get; private set; } // Renamed from Rating1 to represent value clearly
    public int? Difficulty { get; private set; }

    public MissionRating(Guid id, AccountId accountId, Guid missionId, int? ratingValue, int? difficulty) : base(id)
    {
        AccountId = accountId;
        MissionId = missionId;
        RatingValue = ratingValue;
        Difficulty = difficulty;
    }

    private MissionRating() { } // For EF Core
}