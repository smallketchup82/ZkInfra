namespace Zk.Core.Domain.Matchmaking;

public static class MatchmakingConsts
{
    public const int MIN_DURATION_FOR_XP = 240;    // seconds
    public const int MIN_DURATION_FOR_ELO = 60;

    public static int LadderAverageDays = 3;
    public static int LadderActivityDays => GlobalConst.Mode == ModeType.Live ? 30 : 90;
    public const int LADDER_SIZE = 50; // Amount of players shown on ladders
    public const float LADDER_UPDATE_PERIOD = 1; //Ladder is fully updated every X hours
    public const float ELO_TO_NATURAL_RATING_MULTIPLIER_SQUARED = 0.00003313686f;
    public static float NaturalRatingVariancePerDay(float games) => ELO_TO_NATURAL_RATING_MULTIPLIER_SQUARED * 200000 / (games + 400); //whr expected player rating change over time
    public const float NATURAL_RATING_VARIANCE_PER_GAME = ELO_TO_NATURAL_RATING_MULTIPLIER_SQUARED * 500; //whr expected player rating change per game played
    public const float LADDER_ELO_MAX_CHANGE = 50;
    public const float LADDER_ELO_MIN_CHANGE = 1;
    public const float LADDER_ELO_CLASSIC_ELO_K = 32f; //K value of classic elo
    public const float LADDER_ELO_SMOOTHING_FACTOR = 0.8f; //1 for change as fast as whr, 0 for no change
    public const int MAX_LEVEL_FOR_MALUS = 5;
    public const float MAX_MALUS = 400;

    public const int MAP_BANS_PER_PLAYER = 6; // Allow users to enter this many bans in UI
    public const float MAXIMUM_PERCENTAGE_OF_BANNED_MAPS = 0.75f; // Do not ban more than 75% of all maps regardless of player or ban count

    public const double ELO_WEIGHT_MAX = 6;
    public const double ELO_WEIGHT_LEARN_FACTOR = 10;
    public const double ELO_WEIGHT_MALUS_FACTOR = -80;
}
