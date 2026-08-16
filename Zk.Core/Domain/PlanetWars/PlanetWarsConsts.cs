namespace Zk.Core.Domain.PlanetWars;

public static class PlanetWarsConsts
{
    public const int MIN_DURATION_FOR_PLANETWARS = 0;
    public const int MAX_DURATION_FOR_PLANETWARS = 60 * 60 * 3; // 3 hours

    public const double PLANET_METAL_PER_TURN = 1;
    public const double PLANET_WARS_ENERGY_TO_METAL_RATIO = 0.0;
    public const double PLANET_WARS_MAXIMUM_IP = 100.0; //maximum IP on each planet
    public const int PLANET_WARS_VICTORY_POINTS_TO_WIN = 50;
    public const int VICTORY_POINT_DECAY = 1;
    public const int BASE_INFLUENCE_PER_BATTLE = 32;
    public const int INFLUENCE_PER_ATTACKER = 1;
    public const double PLANET_WARS_ATTACKER_METAL = 100;
    public const double PLANET_WARS_DEFENDER_METAL = 100;
    public const int INFLUENCE_PER_SHIP = 1;
    public const double INFLUENCE_PER_TECH = 1;
    public const double INFLUENCE_DECAY = 1;
    public const double INFLUENCE_TO_CAPTURE_PLANET = PLANET_WARS_MAXIMUM_IP / 2 + 0.1;
    public const double INFLUENCE_TO_LOSE_PLANET = 10;
    public const double DROPSHIPS_FOR_FULL_WARP_IP_GAIN = 10;
    public const double SELF_DESTRUCT_REFUND = 0.5;
    public const double BOMBER_KILL_STRUCTURE_CHANCE = 0.1;
    public const double BOMBER_KILL_IP_CHANCE = 1.2;
    public const double BOMBER_KILL_IP_AMOUNT = 1;
    public const double STRUCTURE_INGAME_DISABLE_TIME_MULT = 2;
    public const int DEFAULT_DROPSHIP_CAPACITY = 50;
    public const int DEFAULT_BOMBER_CAPACITY = 50;
    public const int ATTACK_POINTS_FOR_VICTORY = 2;
    public const int ATTACK_POINTS_FOR_DEFEAT = 1;
    public static readonly int? MAX_CLAN_SKILLED_SIZE = null;
    public const int FACTION_CHANNEL_MIN_LEVEL = 2;
    public const bool ROTATE_PW_MAPS = false;
    public const bool REQUIRE_WORMHOLE_TO_TRAVEL = true;
    public const bool CAN_CHANGE_CLAN_FACTION = true;
    public const double MAX_PW_ELO_DIFFERENCE = 120;
    public const int PLANET_WARS_MINUTES_TO_ATTACK_IF_NO_OPTION = 2;
    public const int PLANET_WARS_DROPSHIPS_STAY_FOR_MINUTES = 2 * 60;
    public const int PLANET_WARS_MAX_TEAMSIZE = 4;
    public const double PLANET_WARS_DEFENDER_WIN_KILL_CC_MULTIPLIER = 0.2;
    public const double PLANET_WARS_ATTACKER_WIN_LOSE_CC_MULTIPLIER = 0.5;
    public const int MIN_PLANET_WARS_LEVEL = 5;
    public const int MIN_PLANET_WARS_ELO = -1000;
}
