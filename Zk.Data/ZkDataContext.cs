using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Zk.Data.Ef.Account;
using Zk.Data.Ef.Campaign;
using Zk.Data.Ef.Commander;
using Zk.Data.Ef.Forum;
using Zk.Data.Ef.Polls;
using Zk.Data.Ef.Resources;

using Zk.Core.Domain.PlanetWars;
using Zk.Core.Domain.PlanetWars.Planets;
using Zk.Core.Domain.Social.Factions;

namespace Zk.Data;

public partial class ZkDataContext(DbContextOptions<ZkDataContext> options) : DbContext(options)
{
    public DbSet<AbuseReport> AbuseReports { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<PlayerMetagameProfile> PlayerMetagameProfiles { get; set; }
    public DbSet<AccountBattleAward> AccountBattleAwards { get; set; }
    public DbSet<AccountCampaignJournalProgress> AccountCampaignJournalProgress { get; set; }
    public DbSet<AccountCampaignProgress> AccountCampaignProgress { get; set; }
    public DbSet<AccountCampaignVar> AccountCampaignVars { get; set; }
    public DbSet<AccountForumVote> AccountForumVotes { get; set; }
    public DbSet<AccountIP> AccountIPs { get; set; }
    public DbSet<AccountMapBan> AccountMapBans { get; set; }
    public DbSet<AccountRating> AccountRatings { get; set; }
    public DbSet<AccountPlanet> AccountPlanets { get; set; }
    public DbSet<AccountRole> AccountRoles { get; set; }
    public DbSet<AccountUnlock> AccountUnlocks { get; set; }
    public DbSet<AccountUserID> AccountUserIDs { get; set; }
    public DbSet<Avatar> Avatars { get; set; }
    public DbSet<BlockedCompany> BlockedCompanies { get; set; }
    public DbSet<BlockedHost> BlockedHosts { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<CampaignEvent> CampaignEvents { get; set; }
    public DbSet<CampaignJournal> CampaignJournals { get; set; }
    public DbSet<CampaignJournalVar> CampaignJournalVars { get; set; }
    public DbSet<CampaignLink> CampaignLinks { get; set; }
    public DbSet<CampaignPlanet> CampaignPlanets { get; set; }
    public DbSet<CampaignPlanetVar> CampaignPlanetVars { get; set; }
    public DbSet<CampaignVar> CampaignVars { get; set; }
    public DbSet<Clan> Clans { get; set; }
    public DbSet<Commander> Commanders { get; set; }
    public DbSet<CommanderDecoration> CommanderDecorations { get; set; }
    public DbSet<CommanderDecorationIcon> CommanderDecorationIcons { get; set; }
    public DbSet<CommanderDecorationSlot> CommanderDecorationSlots { get; set; }
    public DbSet<CommanderModule> CommanderModules { get; set; }
    public DbSet<CommanderSlot> CommanderSlots { get; set; }
    public DbSet<Contribution> Contributions { get; set; }
    public DbSet<ContributionJar> ContributionJars { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Faction> Factions { get; set; }
    public DbSet<FactionTreaty> FactionTreaties { get; set; }
    public DbSet<ForumCategory> ForumCategories { get; set; }
    public DbSet<ForumLastRead> ForumLastReads { get; set; }
    public DbSet<ForumPost> ForumPosts { get; set; }
    public DbSet<ForumPostEdit> ForumPostEdits { get; set; }
    public DbSet<ForumThread> ForumThreads { get; set; }
    public DbSet<ForumThreadLastRead> ForumThreadLastReads { get; set; }
    public DbSet<Galaxy> Galaxies { get; set; }
    public DbSet<KudosPurchase> KudosPurchases { get; set; }
    public DbSet<Link> Links { get; set; }
    public DbSet<MapRating> MapRatings { get; set; }
    public DbSet<Mission> Missions { get; set; }
    public DbSet<MissionScore> MissionScores { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Planet> Planets { get; set; }
    public DbSet<PlanetFaction> PlanetFactions { get; set; }
    public DbSet<PlanetOwnerHistory> PlanetOwnerHistories { get; set; }
    public DbSet<PlanetStructure> PlanetStructures { get; set; }
    public DbSet<Poll> Polls { get; set; }
    public DbSet<PollOption> PollOptions { get; set; }
    public DbSet<PollVote> PollVotes { get; set; }
    public DbSet<Punishment> Punishments { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Resource> Resources { get; set; }
    public DbSet<ResourceContentFile> ResourceContentFiles { get; set; }
    public DbSet<ResourceDependency> ResourceDependencies { get; set; }
    public DbSet<RoleType> RoleTypes { get; set; }
    public DbSet<RoleTypeHierarchy> RoleTypeHierarchies { get; set; }
    public DbSet<SpringBattle> SpringBattles { get; set; }
    public DbSet<SpringBattlePlayer> SpringBattlePlayers { get; set; }
    public DbSet<StructureType> StructureTypes { get; set; }
    public DbSet<TreatyEffect> TreatyEffects { get; set; }
    public DbSet<TreatyEffectType> TreatyEffectTypes { get; set; }
    public DbSet<Unlock> Unlocks { get; set; }
    public DbSet<MiscVar> MiscVars { get; set; }
    public DbSet<LobbyChatHistory> LobbyChatHistories { get; set; }
    public DbSet<Word> IndexWords { get; set; }
    public DbSet<ForumPostWord> IndexForumPosts { get; set; }
    public DbSet<AccountRelation> AccountRelations { get; set; }
    public DbSet<SpringBattleBot> SpringBattleBots { get; set; }
    public DbSet<SpringFilesUnitsyncAttempt> SpringFilesUnitsyncAttempts { get; set; }
    // public DbSet<DynamicConfig> DynamicConfigs { get; set; }
    public DbSet<Autohost> Autohosts { get; set; }
    public DbSet<MapPollOption> MapPollOptions { get; set; }
    public DbSet<MapPollOutcome> MapPollOutcomes { get; set; }
    public DbSet<LobbyChannelTopic> LobbyChannelTopics { get; set; }
    public DbSet<LobbyNews> LobbyNews { get; set; }
    public DbSet<GameMode> GameModes { get; set; }

    #region Models

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountID);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.SteamID).IsUnique().HasFilter("[SteamID] IS NOT NULL");

            entity.Property(e => e.Name).IsUnicode(false);
            entity.Property(e => e.Aliases).IsUnicode(false);
            entity.Property(e => e.Country).IsUnicode(false);
            entity.Property(e => e.SteamID).IsUnicode(false).IsRequired(false).HasMaxLength(32);
        });

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AbuseReportsByAccountID)
            .WithOne(e => e.AccountByAccountID)
            .HasForeignKey(e => e.AccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AbuseReportsByReporterAccountID)
            .WithOne(e => e.AccountByReporterAccountID)
            .HasForeignKey(e => e.ReporterAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountBattleAwards)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountCampaignJournalProgresses)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountForumVotes)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountRolesByAccountID)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountUnlocks)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.CampaignEvents)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.Commanders)
            .WithOne(e => e.AccountByAccountID)
            .HasForeignKey(e => e.AccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ContributionsByAccountID)
            .WithOne(e => e.AccountByAccountID)
            .HasForeignKey(e => e.AccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ContributionsByManuallyAddedAccountID)
            .WithOne(e => e.AccountByManuallyAddedID)
            .HasForeignKey(e => e.ManuallyAddedAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ContributionJars)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.GuarantorAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.FactionTreatiesByProposingAccount)
            .WithOne(e => e.AccountByProposingAccountID)
            .HasForeignKey(e => e.ProposingAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.FactionTreatiesByAcceptedAccountID)
            .WithOne(e => e.AccountByAcceptedAccountID)
            .HasForeignKey(e => e.AcceptedAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumLastReads)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumPostEdits)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.EditorAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumThreads)
            .WithOne(e => e.AccountByCreatedAccountID)
            .HasForeignKey(e => e.CreatedAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumThreadsByLastPostAccountID)
            .WithOne(e => e.AccountByLastPostAccountID)
            .HasForeignKey(e => e.LastPostAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumThreadLastReads)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.KudosPurchases)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.Missions)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.MissionScores)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.News)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AuthorAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.Planets)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.OwnerAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PlanetOwnerHistories)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.OwnerAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PlanetStructures)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.OwnerAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountPlanets)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PollsByRoleTargetAccountID)
            .WithOne(e => e.AccountByRoleTargetAccountID)
            .HasForeignKey(e => e.RoleTargetAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PollsByCreatedAccountID)
            .WithOne(e => e.CreatedAccount)
            .HasForeignKey(e => e.CreatedAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PollVotes)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PunishmentsByAccountID)
            .WithOne(e => e.AccountByAccountID)
            .HasForeignKey(e => e.AccountID)
            .IsRequired();

        modelBuilder.Entity<Account>()
            .HasMany(e => e.PunishmentsByCreatedAccountID)
            .WithOne(e => e.AccountByCreatedAccountID)
            .HasForeignKey(e => e.CreatedAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.Ratings)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountRatings)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.Resources)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.TaggedByAccountID)
            .IsRequired(false);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.MapRatings)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.SpringBattles)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.HostAccountID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.SpringBattlePlayers)
            .WithOne(e => e.Account)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasOne(e => e.Clan)
            .WithMany(e => e.Accounts)
            .HasForeignKey(e => e.ClanID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.ForumPosts)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AuthorAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Account>()
            .HasMany(e => e.AccountMapBans)
            .WithOne(e => e.Account)
            .HasForeignKey(e => e.AccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AccountMapBan>()
            .HasOne(e => e.Resource)
            .WithMany()
            .IsRequired();

        modelBuilder.Entity<AccountBattleAward>()
            .HasKey(e => new { e.AccountID, e.SpringBattleID, e.AwardKey });

        modelBuilder.Entity<AccountBattleAward>()
            .Property(e => e.AwardKey)
            .IsUnicode(false);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.AccountCampaignJournalProgresses)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.AccountCampaignProgresses)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.AccountCampaignVars)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.CampaignEvents)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.CampaignJournalVars)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.CampaignLinks)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.CampaignPlanetVars)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Campaign>()
            .HasMany(e => e.CampaignVars)
            .WithOne(e => e.Campaign)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignLink>()
            .HasKey(x => new { x.CampaignID, x.PlanetToUnlockID, x.UnlockingPlanetID });

        modelBuilder.Entity<CampaignJournal>()
            .HasMany(e => e.AccountCampaignJournalProgress)
            .WithOne(e => e.CampaignJournal)
            .HasForeignKey(e => new { e.CampaignID, e.JournalID })
            .IsRequired();

        modelBuilder.Entity<CampaignJournal>()
            .HasMany(e => e.CampaignJournalVars)
            .WithOne(e => e.CampaignJournal)
            .HasForeignKey(e => new { e.CampaignID, e.JournalID })
            .IsRequired();

        modelBuilder.Entity<CampaignPlanet>().HasKey(x => new { x.CampaignID, x.PlanetID });

        modelBuilder.Entity<CampaignPlanet>()
            .Property(e => e.Name)
            .IsUnicode(false);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.AccountCampaignProgress)
            .WithOne(e => e.CampaignPlanet)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.CampaignEvents)
            .WithOne(e => e.CampaignPlanet)
            .HasForeignKey(e => new { e.CampaignID, e.PlanetID })
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.CampaignJournals)
            .WithOne(e => e.CampaignPlanet)
            .IsRequired(false);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.CampaignLinksByPlanetToUnlock)
            .WithOne(e => e.PlanetToUnlock)
            .HasForeignKey(e => new { e.CampaignID, e.PlanetToUnlockID })
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.CampaignLinksByUnlockingPlanet)
            .WithOne(e => e.UnlockingPlanet)
            .HasForeignKey(e => new { e.CampaignID, e.UnlockingPlanetID })
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignPlanet>()
            .HasMany(e => e.CampaignPlanetVars)
            .WithOne(e => e.CampaignPlanet)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignVar>()
            .HasMany(e => e.AccountCampaignVars)
            .WithOne(e => e.CampaignVar)
            .HasForeignKey(e => new { e.CampaignID, e.VarID })
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignVar>()
            .HasMany(e => e.CampaignJournalVars)
            .WithOne(e => e.CampaignVar)
            .HasForeignKey(e => new { e.CampaignID, e.RequiredVarID })
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CampaignVar>()
            .HasMany(e => e.CampaignPlanetVars)
            .WithOne(e => e.CampaignVar)
            .HasForeignKey(e => new { e.CampaignID, e.RequiredVarID })
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Clan>()
            .Property(e => e.ClanName)
            .IsUnicode(false);

        modelBuilder.Entity<Clan>()
            .Property(e => e.Description)
            .IsUnicode(false);

        modelBuilder.Entity<Clan>()
            .Property(e => e.Password)
            .IsUnicode(false);

        modelBuilder.Entity<Clan>()
            .Property(e => e.Shortcut)
            .IsUnicode(false);

        modelBuilder.Entity<Clan>()
            .HasMany(e => e.AccountRoles)
            .WithOne(e => e.Clan)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Clan>()
            .HasMany(e => e.ForumThreads)
            .WithOne(e => e.Clan)
            .HasForeignKey(e => e.RestrictedClanID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Clan>()
            .HasMany(e => e.PlanetOwnerHistories)
            .WithOne(e => e.Clan)
            .HasForeignKey(e => e.OwnerClanID)
            .IsRequired(false);

        modelBuilder.Entity<Clan>()
            .HasMany(e => e.Events)
            .WithMany(e => e.Clans)
            .UsingEntity(j => j.ToTable("EventClan"));

        modelBuilder.Entity<Clan>()
            .HasMany(e => e.Polls)
            .WithOne(e => e.Clan)
            .HasForeignKey(e => e.RestrictClanID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CommanderDecorationSlot>()
            .HasMany(e => e.CommanderDecorations)
            .WithOne(e => e.CommanderDecorationSlot)
            .HasForeignKey(e => e.SlotID)
            .IsRequired();

        modelBuilder.Entity<CommanderSlot>()
            .HasMany(e => e.CommanderModules)
            .WithOne(e => e.CommanderSlot)
            .HasForeignKey(e => e.SlotID)
            .IsRequired();

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Accounts)
            .WithMany(e => e.Events)
            .UsingEntity(j => j.ToTable("EventAccount"));

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Factions)
            .WithMany(e => e.Events)
            .UsingEntity(j => j.ToTable("EventFaction"));

        modelBuilder.Entity<Event>()
            .HasMany(e => e.Planets)
            .WithMany(e => e.Events)
            .UsingEntity(j => j.ToTable("EventPlanet"));

        modelBuilder.Entity<Event>()
            .HasMany(e => e.SpringBattles)
            .WithMany(e => e.Events)
            .UsingEntity(j => j.ToTable("EventSpringBattle"));

        modelBuilder.Entity<Faction>()
            .Property(e => e.Color)
            .IsUnicode(false);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.FactionTreatiesByProposingFaction)
            .WithOne(e => e.FactionByProposingFactionID)
            .HasForeignKey(e => e.ProposingFactionID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.FactionTreatiesByAcceptingFaction)
            .WithOne(e => e.FactionByAcceptingFactionID)
            .HasForeignKey(e => e.AcceptingFactionID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.Planets)
            .WithOne(e => e.Faction)
            .HasForeignKey(e => e.OwnerFactionID)
            .IsRequired(false);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.PlanetFactions)
            .WithOne(e => e.Faction)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.PlanetOwnerHistories)
            .WithOne(e => e.Faction)
            .HasForeignKey(e => e.OwnerFactionID)
            .IsRequired(false);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.Polls)
            .WithOne(e => e.Faction)
            .HasForeignKey(e => e.RestrictFactionID)
            .IsRequired(false);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.RoleTypes)
            .WithOne(e => e.Faction)
            .HasForeignKey(e => e.RestrictFactionID)
            .IsRequired(false);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.TreatyEffectsByGivingFactionID)
            .WithOne(e => e.FactionByGivingFactionID)
            .HasForeignKey(e => e.GivingFactionID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Faction>()
            .HasMany(e => e.TreatyEffectsByReceivingFactionID)
            .WithOne(e => e.FactionByReceivingFactionID)
            .HasForeignKey(e => e.ReceivingFactionID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ForumCategory>()
            .HasMany(e => e.ChildForumCategories)
            .WithOne(e => e.ParentForumCategory)
            .HasForeignKey(e => e.ParentForumCategoryID)
            .IsRequired(false);

        modelBuilder.Entity<ForumCategory>()
            .HasMany(e => e.ForumLastReads)
            .WithOne(e => e.ForumCategory)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ForumCategory>()
            .HasMany(e => e.ForumThreads)
            .WithOne(e => e.ForumCategory)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ForumThread>()
            .HasMany(e => e.Clans)
            .WithOne(e => e.ForumThread)
            .HasForeignKey(e => e.ForumThreadID)
            .IsRequired(false);

        modelBuilder.Entity<ForumThread>()
            .HasMany(e => e.Missions)
            .WithOne(e => e.ForumThread)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ForumThread>()
            .HasMany(e => e.News)
            .WithOne(e => e.ForumThread)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ForumThread>()
            .HasMany(e => e.ForumPosts)
            .WithOne(e => e.ForumThread)
            .HasForeignKey(e => e.ForumThreadID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Galaxy>()
            .Property(e => e.MatchMakerState)
            .IsUnicode(false);

        modelBuilder.Entity<Mission>()
            .Property(e => e.Description)
            .IsUnicode(false);

        modelBuilder.Entity<Mission>()
            .Property(e => e.DescriptionStory)
            .IsUnicode(false);

        modelBuilder.Entity<Mission>()
            .Property(e => e.TokenCondition)
            .IsUnicode(false);

        modelBuilder.Entity<Mission>()
            .HasMany(e => e.CampaignPlanets)
            .WithOne(e => e.Mission)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mission>()
            .HasMany(e => e.Ratings)
            .WithOne(e => e.Mission)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Mission>()
            .HasMany(e => e.Resources)
            .WithOne(e => e.Mission)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<News>()
            .Property(e => e.Text)
            .IsUnicode(false);

        modelBuilder.Entity<CampaignEvent>()
            .HasOne(x => x.Campaign)
            .WithMany(x => x.CampaignEvents)
            .HasForeignKey(x => x.CampaignID)
            .IsRequired();

        modelBuilder.Entity<Planet>()
            .Property(e => e.Name)
            .IsUnicode(false);

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.AccountPlanets)
            .WithOne(e => e.Planet)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.LinksByPlanetID1)
            .WithOne(e => e.PlanetByPlanetID1)
            .HasForeignKey(e => e.PlanetID1)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.LinksByPlanetID2)
            .WithOne(e => e.PlanetByPlanetID2)
            .HasForeignKey(e => e.PlanetID2)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.PlanetFactions)
            .WithOne(e => e.Planet)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.PlanetStructures)
            .WithOne(e => e.Planet)
            .HasForeignKey(e => e.PlanetID)
            .IsRequired();

        modelBuilder.Entity<Planet>()
            .HasMany(e => e.PlanetStructuresByTargetPlanetID)
            .WithOne(e => e.PlanetByTargetPlanetID)
            .HasForeignKey(e => e.TargetPlanetID)
            .IsRequired(false);

        modelBuilder.Entity<PollOption>()
            .HasMany(e => e.PollVotes)
            .WithOne(e => e.PollOption)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Resource>()
            .HasMany(e => e.Planets)
            .WithOne(e => e.Resource)
            .HasForeignKey(e => e.MapResourceID)
            .IsRequired(false);

        modelBuilder.Entity<Resource>()
            .HasMany(e => e.SpringBattlesByModID)
            .WithOne(e => e.ResourceByModResourceID)
            .HasForeignKey(e => e.ModResourceID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Resource>()
            .HasMany(e => e.SpringBattlesByMapResourceID)
            .WithOne(e => e.ResourceByMapResourceID)
            .HasForeignKey(e => e.MapResourceID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Resource>()
            .HasMany(e => e.BansByAccountID)
            .WithOne(e => e.Resource)
            .HasForeignKey(e => e.BannedMapResourceID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ResourceContentFile>()
            .Property(e => e.Md5)
            .IsFixedLength()
            .IsUnicode(false);

        modelBuilder.Entity<ResourceContentFile>()
            .Property(e => e.Links)
            .IsUnicode(false);

        modelBuilder.Entity<ResourceDependency>()
            .Property(e => e.NeedsInternalName)
            .IsUnicode(false);

        modelBuilder.Entity<RoleType>()
            .HasMany(e => e.Polls)
            .WithOne(e => e.RoleType)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RoleType>()
            .HasMany(e => e.RoleTypeHierarchiesByMasterRoleTypeID)
            .WithOne(e => e.MasterRoleType)
            .HasForeignKey(e => e.MasterRoleTypeID)
            .IsRequired();

        modelBuilder.Entity<RoleType>()
            .HasMany(e => e.RoleTypeHierarchiesBySlaveRoleTypeID)
            .WithOne(e => e.SlaveRoleType)
            .HasForeignKey(e => e.SlaveRoleTypeID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SpringBattle>()
            .Property(e => e.EngineGameID)
            .IsUnicode(false);

        modelBuilder.Entity<StructureType>()
            .HasMany(e => e.PlanetStructures)
            .WithOne(e => e.StructureType)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TreatyEffectType>()
            .HasMany(e => e.TreatyEffects)
            .WithOne(e => e.TreatyEffectType)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.Commanders)
            .WithOne(e => e.Unlock)
            .HasForeignKey(e => e.ChassisUnlockID)
            .IsRequired();

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.CommanderDecorations)
            .WithOne(e => e.Unlock)
            .HasForeignKey(e => e.DecorationUnlockID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Unlock>()
            .HasOne(e => e.CommanderDecorationIcon)
            .WithOne(e => e.Unlock)
            .HasForeignKey<CommanderDecorationIcon>(e => e.DecorationUnlockID)
            .IsRequired();

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.CommanderModules)
            .WithOne(e => e.Unlock)
            .HasForeignKey(e => e.ModuleUnlockID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.KudosPurchases)
            .WithOne(e => e.Unlock)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.StructureTypes)
            .WithOne(e => e.Unlock)
            .HasForeignKey(e => e.EffectUnlockID)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Unlock>()
            .HasMany(e => e.ChildUnlocks)
            .WithOne(e => e.ParentUnlock)
            .HasForeignKey(e => e.RequiredUnlockID)
            .IsRequired(false);

        modelBuilder.Entity<AccountRelation>()
            .HasOne(x => x.Target)
            .WithMany(x => x.RelalationsByTarget)
            .HasForeignKey(x => x.TargetAccountID)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }

    #endregion

    public static event EventHandler<ZkEntityEntry>? BeforeEntityChange;
    public static event EventHandler<ZkEntityEntry>? AfterEntityChange;

    public class ZkEntityEntry(object entity, EntityState state, ZkDataContext context)
    {
        public object Entity { get; private set; } = entity;
        public EntityState State { get; private set; } = state;
        public ZkDataContext Context { get; private set; } = context;
    }

    public override int SaveChanges()
    {
        try
        {
            List<ZkEntityEntry> changes = getChanges();
            runBeforeEntityChangeEvents(changes);
            int ret = base.SaveChanges();
            runAfterEntityChangeEvents(changes);
            return ret;
        }
        catch (DbUpdateException e)
        {
            Trace.TraceError("DbUpdateException: {0}", e);
            throw new ApplicationException($"Database update failed: {e.InnerException?.Message ?? e.Message}", e);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ZkEntityEntry> changes = getChanges();
            runBeforeEntityChangeEvents(changes);
            int ret = await base.SaveChangesAsync(cancellationToken);
            runAfterEntityChangeEvents(changes);
            return ret;
        }
        catch (DbUpdateException e)
        {
            Trace.TraceError("DbUpdateException: {0}", e);
            throw new ApplicationException($"Database update failed: {e.InnerException?.Message ?? e.Message}", e);
        }
    }

    private void runAfterEntityChangeEvents(List<ZkEntityEntry> changes)
    {
        foreach (ZkEntityEntry change in changes)
        {
            var ic = change.Entity as IEntityAfterChange;
            ic?.AfterChange(change);
            AfterEntityChange?.Invoke(this, change);
        }
    }

    private void runBeforeEntityChangeEvents(List<ZkEntityEntry> changes)
    {
        foreach (ZkEntityEntry change in changes)
        {
            var ic = change.Entity as IEntityBeforeChange;
            ic?.BeforeChange(change);
            BeforeEntityChange?.Invoke(this, change);
        }
    }

    private List<ZkEntityEntry> getChanges()
    {
        return ChangeTracker.Entries()
            .Where(x => x.State is EntityState.Modified or EntityState.Added or EntityState.Deleted)
            .Select(x => new ZkEntityEntry(x.Entity, x.State, this))
            .ToList();
    }
}