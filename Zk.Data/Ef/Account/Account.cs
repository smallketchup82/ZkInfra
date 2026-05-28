using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zk.Data.Ef.Campaign;
using Zk.Data.Ef.Forum;
using Zk.Data.Enums;

namespace Zk.Data.Ef.Account
{
    public sealed class Account
    {
        #region Identity

        // ReSharper disable once InconsistentNaming
        public int AccountID { get; set; }

        [Required] [StringLength(200)] public required string Name { get; set; }

        [StringLength(8000)] public string? Aliases { get; set; }

        [StringLength(200)] public required string Email { get; set; }

        [StringLength(5)] public string Country { get; set; } = "??";

        // ReSharper disable once InconsistentNaming
        public string? SteamID { get; set; }

        [StringLength(200)] public string? SteamName { get; set; }

        [StringLength(50)] public string? Avatar { get; set; }

        public DevLevel DevLevel { get; set; }

        public AdminLevel AdminLevel { get; set; }

        public bool IsTourneyController { get; set; }

        public bool IsBot { get; set; }

        [StringLength(200)] public string? SpecialNote { get; set; }

        #endregion

        #region Basic Information

        public int Xp { get; set; }
        public int Level { get; set; }
        public int Rank { get; set; }
        public int MissionRunCount { get; set; }
        public Clan? Clan { get; set; }

        // ReSharper disable once InconsistentNaming
        public int? ClanID { get; set; }

        public Faction? Faction { get; set; }

        // ReSharper disable once InconsistentNaming
        public int? FactionID { get; set; }

        [StringLength(200)] public string? LobbyVersion { get; set; }

        #endregion

        #region Authentication

        public DateTime FirstLogin { get; set; } = DateTime.Now;
        public DateTime LastLogin { get; set; } = DateTime.Now;
        public DateTime LastLogout { get; set; } = DateTime.Now;
        public DateTime LastChatRead { get; set; } = DateTime.Now;

        [NotMapped] public string? NewPasswordPlain { get; set; }

        [StringLength(150)] public string? PasswordBcrypt { get; set; }

        /// <summary>
        /// Store last pub key of this account's client
        /// </summary>
        [StringLength(2048)]
        public string? LastPubKey { get; set; }

        #endregion

        #region Settings & Restrictions

        public bool CanPlayMultiplayer { get; set; } = true;
        public bool IsDeleted { get; set; }
        public bool HideCountry { get; set; }
        public bool HasVpnException { get; set; }

        #endregion

        /// <summary>
        /// The planet wars stats for this user
        /// </summary>
        /// <remarks>This will need to be explicitly loaded.</remarks>
        public AccountPlanetWarsProfile PlanetWarsProfile { get; set; } = new();

        public int ForumTotalUpvotes { get; set; }
        public int ForumTotalDownvotes { get; set; }
        public int? VotesAvailable { get; set; }

        public bool HasKudos { get; set; } // TODO: See if this can be removed

        [StringLength(200)]
        public string? PurchasedDlc { get; set; }

        public int Cpu { get; set; }

        [Obsolete("Do not use")] public int? LobbyID { get; set; }

        #region Relations

        public ICollection<AbuseReport> AbuseReportsByAccountID { get; set; } = new HashSet<AbuseReport>();
        public ICollection<AbuseReport> AbuseReportsByReporterAccountID { get; set; } = new HashSet<AbuseReport>();
        public ICollection<AccountRating> AccountRatings { get; set; } = new HashSet<AccountRating>();
        public ICollection<AccountBattleAward> AccountBattleAwards { get; set; } = new HashSet<AccountBattleAward>();

        public ICollection<AccountCampaignJournalProgress> AccountCampaignJournalProgresses { get; set; } =
            new HashSet<AccountCampaignJournalProgress>();

        public ICollection<AccountCampaignProgress> AccountCampaignProgress { get; set; } =
            new HashSet<AccountCampaignProgress>();

        public ICollection<AccountCampaignVar> AccountCampaignVars { get; set; } = new HashSet<AccountCampaignVar>();
        public ICollection<AccountForumVote> AccountForumVotes { get; set; } = new HashSet<AccountForumVote>();
        public ICollection<AccountIP> AccountIPs { get; set; } = new HashSet<AccountIP>();
        public ICollection<AccountMapBan> AccountMapBans { get; set; } = new HashSet<AccountMapBan>();
        public ICollection<AccountRole> AccountRolesByAccountID { get; set; } = new HashSet<AccountRole>();
        public ICollection<AccountUnlock> AccountUnlocks { get; set; } = new HashSet<AccountUnlock>();
        public ICollection<AccountUserID> AccountUserIDs { get; set; } = new HashSet<AccountUserID>();
        public ICollection<CampaignEvent> CampaignEvents { get; set; } = new HashSet<CampaignEvent>();
        public ICollection<Commander> Commanders { get; set; } = new HashSet<Commander>();
        public ICollection<Contribution> ContributionsByAccountID { get; set; } = new HashSet<Contribution>();

        public ICollection<Contribution> ContributionsByManuallyAddedAccountID { get; set; } =
            new HashSet<Contribution>();

        public ICollection<ContributionJar> ContributionJars { get; set; } = new HashSet<ContributionJar>();

        public ICollection<FactionTreaty> FactionTreatiesByProposingAccount { get; set; } =
            new HashSet<FactionTreaty>();

        public ICollection<FactionTreaty> FactionTreatiesByAcceptedAccountID { get; set; } =
            new HashSet<FactionTreaty>();

        public ICollection<ForumLastRead> ForumLastReads { get; set; } = new HashSet<ForumLastRead>();
        public ICollection<ForumPostEdit> ForumPostEdits { get; set; } = new HashSet<ForumPostEdit>();
        public ICollection<ForumPost> ForumPosts { get; set; } = new HashSet<ForumPost>();
        public ICollection<ForumThread> ForumThreads { get; set; } = new HashSet<ForumThread>();
        public ICollection<ForumThread> ForumThreadsByLastPostAccountID { get; set; } = new HashSet<ForumThread>();
        public ICollection<ForumThreadLastRead> ForumThreadLastReads { get; set; } = new HashSet<ForumThreadLastRead>();
        public ICollection<KudosPurchase> KudosPurchases { get; set; } = new HashSet<KudosPurchase>();
        public ICollection<Mission> Missions { get; set; } = new HashSet<Mission>();
        public ICollection<MissionScore> MissionScores { get; set; } = new HashSet<MissionScore>();
        public ICollection<News> News { get; set; } = new HashSet<News>();
        public ICollection<Planet> Planets { get; set; } = new HashSet<Planet>();
        public ICollection<PlanetOwnerHistory> PlanetOwnerHistories { get; set; } = new HashSet<PlanetOwnerHistory>();
        public ICollection<PlanetStructure> PlanetStructures { get; set; } = new HashSet<PlanetStructure>();
        public ICollection<AccountPlanet> AccountPlanets { get; set; } = new HashSet<AccountPlanet>();
        public ICollection<Poll> PollsByRoleTargetAccountID { get; set; } = new HashSet<Poll>();
        public ICollection<Poll> PollsByCreatedAccountID { get; set; } = new HashSet<Poll>();
        public ICollection<PollVote> PollVotes { get; set; } = new HashSet<PollVote>();
        public ICollection<Punishment> PunishmentsByAccountID { get; set; } = new HashSet<Punishment>();
        public ICollection<Punishment> PunishmentsByCreatedAccountID { get; set; } = new HashSet<Punishment>();
        public ICollection<Rating> Ratings { get; set; } = new HashSet<Rating>();
        public ICollection<Resource> Resources { get; set; } = new HashSet<Resource>();
        public ICollection<MapRating> MapRatings { get; set; } = new HashSet<MapRating>();
        public ICollection<SpringBattle> SpringBattles { get; set; } = new HashSet<SpringBattle>();
        public ICollection<SpringBattlePlayer> SpringBattlePlayers { get; set; } = new HashSet<SpringBattlePlayer>();
        public ICollection<Event> Events { get; set; } = new HashSet<Event>();

        [InverseProperty("Owner")]
        public ICollection<AccountRelation> RelalationsByOwner { get; set; } = new List<AccountRelation>();

        [InverseProperty("Target")]
        public ICollection<AccountRelation> RelalationsByTarget { get; set; } = new List<AccountRelation>();

        #endregion

        /*
        [NotMapped]
        public int AvailableXP
        {
            get
            {
                return GetXpForLevel(Level) -
                    AccountUnlocks.Sum(x =>
                        (int?)(x.Unlock.XpCost * (x.Count - KudosPurchases.Count(y => y.UnlockID == x.UnlockID)))) ?? 0;
            }
        }

        [NotMapped]
        public int KudosGained
        {
            get { return ContributionsByAccountID.Sum(x => (int?)x.KudosValue) ?? 0; }
        }

        [NotMapped]
        public int KudosDonated
        {
            get
            {
                return ContributionsByAccountID.Where(x => x.ManuallyAddedAccountID == null)
                    .Sum(x => (int?)x.KudosValue) ?? 0;
            }
        }

        [NotMapped]
        public int KudosSpent
        {
            get { return KudosPurchases.Sum(x => (int?)x.KudosValue) ?? 0; }
        }
    */
    }
}