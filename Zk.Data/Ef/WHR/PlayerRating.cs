using System;
using System.Text.Json.Serialization;
using Zk.Core;

namespace Zk.Data.Ef.WHR
{
    [Serializable]
    public class PlayerRating
    {
        public float Percentile;
        public int Rank;
        public float RealElo;
        public float LadderElo;
        public float EloStdev {
            get
            {
                return (float)Math.Sqrt((LastNaturalRatingVar + (CurrentDate - LastGameDate) * NaturalRatingVariancePerDay) / GlobalConst.ELO_TO_NATURAL_RATING_MULTIPLIER_SQUARED);
            }
        }
        public float Elo {
            get
            {
                return RealElo; //todo: implement simplified derating
            }
        }
        public bool Ranked;

        [JsonInclude]
        public readonly float LastNaturalRatingVar;
        [JsonInclude]
        public readonly float NaturalRatingVariancePerDay;
        [JsonInclude]
        public readonly int LastGameDate;
        [JsonInclude]
        private int CurrentDate;

        public void ApplyLadderUpdate(int Rank, float Percentile, int CurrentDate, bool Ranked)
        {
            this.Rank = Rank;
            this.Percentile = Percentile;
            this.CurrentDate = CurrentDate;
            this.Ranked = Ranked;
        }

        public PlayerRating(PlayerRating p) : this(p.Rank, p.Percentile, p.RealElo, p.LastNaturalRatingVar, p.NaturalRatingVariancePerDay, p.LastGameDate, p.CurrentDate, p.LadderElo, p.Ranked)
        {

        }

        [JsonConstructor]
        public PlayerRating(int Rank, float Percentile, float RealElo, float LastNaturalRatingVar, float LastW2, int LastGameDate, int CurrentDate, float LadderElo, bool Ranked)
        {
            this.Percentile = Percentile;
            this.Rank = Rank;
            this.RealElo = RealElo;
            this.LastNaturalRatingVar = LastNaturalRatingVar;
            this.LastGameDate = LastGameDate;
            this.CurrentDate = CurrentDate;
            this.NaturalRatingVariancePerDay = LastW2;
            this.LadderElo = LadderElo;
            this.Ranked = Ranked;
        }
    }
}
