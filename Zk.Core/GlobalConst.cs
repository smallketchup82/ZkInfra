namespace Zk.Core
{
    public enum ModeType
    {
        Local = 0, // localhost debugging
        Test = 1, // test.zero-k.info
        Live = 2, // LIVE 
    }

    public static class GlobalConst
    {
        static ModeType mode;

        /// <summary>
        /// Mode of operation / environment (local/test/live) - determined either by settings or by compile value
        /// </summary>
        public static ModeType Mode
        {
            get { return mode; }
            set { setMode(value);}
        }
        public static string SpringieDataDir { get; set; } = @"c:\projekty\springie_spring"; // todo hack solve

        static GlobalConst()
        {
#if LIVE
                Mode = ModeType.Live;
#elif TEST
                Mode = ModeType.Test;
#else
            Mode = ModeType.Local;
#endif
        }

        static void setMode(ModeType newMode)
        {
            switch (newMode) {
                case ModeType.Local:
                    BaseSiteUrl = "https://localhost:44301";
                    ZkDataContextConnectionString = @"Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=zero-k_local;Integrated Security=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=2000";

                    LobbyServerHost = "localhost";
                    LobbyServerPort = 8200;

                    OldSpringLobbyPort = 7000;
                    UdpHostingPortStart = 8452;
                    AutoMigrateDatabase = true;
                    break;
                case ModeType.Test:
                    BaseSiteUrl = "http://test.zero-k.info";
                    ZkDataContextConnectionString =
                        "Data Source=test.zero-k.info;Initial Catalog=zero-k_test;Persist Security Info=True;User ID=zero-k;Password=zkdevpass1;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=2000;";

                    LobbyServerHost = "test.zero-k.info";
                    LobbyServerPort = 8202;

                    OldSpringLobbyPort = 7000;

                    UdpHostingPortStart = 7452;
                    AutoMigrateDatabase = false;
                    break;
                case ModeType.Live:
                    BaseSiteUrl = "http://zero-k.info";
                    ZkDataContextConnectionString =
                        "Data Source=zero-k.info;Initial Catalog=zero-k;Persist Security Info=True;User ID=zero-k;Password=zkdevpass1;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=2000;";

                    LobbyServerHost = "zero-k.info";
                    LobbyServerPort = 8200;

                    OldSpringLobbyPort = 8200;

                    UdpHostingPortStart = 8452;
                    AutoMigrateDatabase = false;
                    break;
            }

            ResourceBaseUrl = string.Format("{0}/Resources", BaseSiteUrl);
            BaseImageUrl = string.Format("{0}/img/", BaseSiteUrl);
            SelfUpdaterBaseUrl = string.Format("{0}/lobby", BaseSiteUrl);

            mode = newMode;
        }

        public static string OldSpringLobbyHost = "lobby.springrts.com";
        public static int OldSpringLobbyPort;

        public static string ZkDataContextConnectionString;

        public static string BaseImageUrl;
        public static string BaseSiteUrl;

        public const string SPRINGFILES_BASE_URL = "https://springfiles.springrts.com/";

        public static string DefaultZkTag => Mode == ModeType.Live ? "zk:stable" : "zk:test";
        public static string DefaultChobbyTag => Mode == ModeType.Live ? "zkmenu:stable" : "zkmenu:test";

        public static string SiteDiskPath = @"c:\projekty\zero-k.info\www";

        public const int STEAM_APP_ID = 334920;
        public const int ZK_LOBBY_USER_CPU = 6667;
        public const int ZK_LOBBY_USER_CPU_LINUX = 6668;
        public const int MAX_USERNAME_LENGTH = 25;
        public const int COMMANDER_PROFILE_COUNT = 6;
        public const int NUM_COMMANDER_LEVELS = 5;
        public const int MAX_COMMANDER_NAME_LENGTH = 20;

        public const string DEFAULT_ENGINE_OVERRIDE = "104.0.1-287-gf7b0fcc"; // hack for ZKL using tasclient's engine - override here for missions etc

        public const int XP_FOR_MISSION_OR_BOTS = 25;
        public const int XP_FOR_MISSION_OR_BOTS_VICTORY = 50;

        public const string SESSION_TOKEN_VARIABLE = "asmallcake";

        public const string MISSION_SCRIPT_FILE_NAME = "_missionScript.txt";
        public const string MISSION_SLOTS_FILE_NAME = "_missionSlots.xml";

        public const string NIGHTWATCH_NAME = "Nightwatch";

        public const string MODERATOR_CHANNEL = "zkadmin";
        public const string TOP20_CHANNEL = "zktop20";
        public const string USER_LOG_CHANNEL = "zklog";
        public const string CORE_CHANNEL = "zkcore";

        public const string LOBBY_ACCESS_COOKIE_NAME = "zk_lobby";

        public const string METAL_ICON = "/img/luaui/ibeam.png";
        public const string ENERGY_ICON = "/img/luaui/energy.png";
        public const string BOMBER_ICON = "/img/fleets/neutral.png";
        public const string WARP_ICON = "/img/warpcore.png";

        public const bool VPN_CHECK_ENABLED = true;

        public const double EUROS_TO_KUDOS = 10.0;
        public const string TEAM_EMAIL = "Zero-K team <team@zero-k.info>";

        public const int KUDOS_FOR_BRONZE = 100;
        public const int KUDOS_FOR_SILVER = 250;
        public const int KUDOS_FOR_GOLD = 500;
        public const int KUDOS_FOR_DIAMOND = 1000;

        public const int FORUM_POSTS_PER_PAGE = 20;
        public const int MIN_LEVEL_FOR_FORUM_VOTE = 2;
        public const int MIN_NET_KARMA_TO_VOTE = -30;
        public const int POST_VOTE_HIDE_THRESHOLD = -6;
        public const bool ONLY_ADMINS_SEE_POST_VOTERS = false;

        public const int WIKI_EDIT_LEVEL = 20;

        public const int TCP_LINGER_STATE_SECONDS = 5;
        public const bool TCP_LINGER_STATE_ENABLED = true;

        public const int DELUGE_CHANNEL_DISPLAY_USERS = 40;

        public const int LOBBY_THROTTLE_BYTES_PER_SECOND = 2000;
        public const int LOBBY_MAX_MESSAGE_SIZE = 2000;
        public const int MILLISECONDS_PER_CHARACTER = 50; //Maximum allowed chat messaging rate before it is considered spam, 80ms is equivalent to 120 WPM, which covers typing speeds of anyone short of a stenographer.
        public const int MIN_MILLISECONDS_BETWEEN_MESSAGES = 1000; //Disallow sending more than one message per this interval

        public static int UdpHostingPortStart;

        public static string ResourceBaseUrl;
        public static string SelfUpdaterBaseUrl;
        public static string LobbyServerHost;
        public static int LobbyServerPort;
        public static bool LobbyServerUpdateSpectatorsInstantly = false;

        public static bool AutoMigrateDatabase { get; private set; }

        const string token_part = "9wqN1H1ojO";

        public static string CrashReportGithubToken = "ghp_LN6hibzKlqv8UOWUAf8SWgjsMn" + token_part;

        public static string GameAnalyticsGameKey = "5197842fb91cbc18a7291436337232af";
        private const string token_part2 = "68b318aa1f701165";
        public static string GameAnalyticsToken = "9a815450a" + "0058bc6" + "4812a4d9" + token_part2;

        public const string ZERO_K_DISCORD_ID = "389176180877688832";

        public static string UnitSyncEngine = "unitsync";

        public static int SteamContributionJarId = 2;
        public static Dictionary<ulong, int> DlcToKudos = new Dictionary<ulong, int>() { { 842950, 100 }, { 842951, 250 }, { 842952, 500 } };

        public static DateTime SteamRelease = new DateTime(2018, 4, 27, 8, 0, 0, DateTimeKind.Utc);
        public static bool IsLongAfterSteam => DateTime.UtcNow.Subtract(SteamRelease).TotalDays > 14;
        public static bool IsAfterSteam => DateTime.UtcNow.Subtract(SteamRelease).TotalMilliseconds > 0;
    }
}
