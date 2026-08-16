using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Matchmaking.Ratings;

public sealed class PlayerRating : Entity<Guid>
{
    // Identity Boundaries (Using Primitive Records)
    public AccountId AccountId { get; private set; }
    public RatingCategory RatingCategory { get; private set; }

    // Real-Time Skill Metrics
    public float Percentile { get; private set; }
    public bool IsRanked { get; private set; }
    public float RealElo { get; private set; }
    public float Elo { get; private set; }
    public float LadderElo { get; private set; }
    public float EloStdev { get; private set; }
    public int Rank { get; private set; }

    // Historical Variance Audits (Required for WHR Derating Hydration)
    public float LastNaturalRatingVar { get; private set; }
    public float NaturalRatingVariancePerDay { get; private set; }
    public int LastGameDate { get; private set; }
    public int CurrentDate { get; private set; }

    private PlayerRating() { }
}