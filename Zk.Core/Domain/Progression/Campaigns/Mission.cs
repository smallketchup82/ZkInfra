using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class Mission : Entity<Guid>
{
    private int MissionID { get; set; }
    private int? CampaignID { get; set; }
    private int AccountID { get; set; }
    private int ForumThreadID { get; set; }
    private int? RatingPollID { get; set; }
    private int? DifficultyRatingPollID { get; set; }

    public string Name { get; private set; }
    public string Mod { get; private set; }
    public string Map { get; private set; }
    public byte[] Mutator { get; private set; }
    public byte[] Image { get; private set; }
    public string Description { get; private set; }
    public string DescriptionStory { get; private set; }
    public DateTime CreatedTime { get; private set; }
    public DateTime ModifiedTime { get; private set; }
    public string ScoringMethod { get; private set; }
    public string TopScoreLine { get; private set; }
    public string MissionEditorVersion { get; private set; }
    public string SpringVersion { get; private set; }
    public int Revision { get; private set; }
    public string Script { get; private set; }
    public string TokenCondition { get; private set; }
    public Guid? CampaignId { get; private set; }
    public AccountId AccountId { get; private set; }
    public string ModOptions { get; private set; }
    public string ModRapidTag { get; private set; }
    public int MinHumans { get; private set; }
    public int MaxHumans { get; private set; }
    public bool IsScriptMission { get; private set; }
    public int MissionRunCount { get; private set; }
    public bool IsDeleted { get; private set; }
    public string ManualDependencies { get; private set; }
    public float? Rating { get; private set; }
    public float? Difficulty { get; private set; }
    public bool IsCoop { get; private set; }
    public Guid? ForumThreadId { get; private set; }
    public float? FeaturedOrder { get; private set; }
    public Guid? RatingPollId { get; private set; }
    public Guid? DifficultyRatingPollId { get; private set; }
    public bool RequiredForMultiplayer { get; private set; }

    private string _authorName;
    public string AuthorName
    {
        get => _authorName;
        set => _authorName = value;
    }

    public Mission(Guid id, string name, string mod, string map, byte[] mutator, byte[] image, string description, 
                   string descriptionStory, DateTime createdTime, DateTime modifiedTime, string scoringMethod, 
                   string topScoreLine, string missionEditorVersion, string springVersion, int revision, string script, 
                   string tokenCondition, Guid? campaignId, AccountId accountId, string modOptions, string modRapidTag, 
                   int minHumans, int maxHumans, bool isScriptMission, int missionRunCount, bool isDeleted, 
                   string manualDependencies, float? rating, float? difficulty, bool isCoop, Guid? forumThreadId, 
                   float? featuredOrder, Guid? ratingPollId, Guid? difficultyRatingPollId, bool requiredForMultiplayer, string authorName) : base(id)
    {
        Name = name;
        Mod = mod;
        Map = map;
        Mutator = mutator;
        Image = image;
        Description = description;
        DescriptionStory = descriptionStory;
        CreatedTime = createdTime;
        ModifiedTime = modifiedTime;
        ScoringMethod = scoringMethod;
        TopScoreLine = topScoreLine;
        MissionEditorVersion = missionEditorVersion;
        SpringVersion = springVersion;
        Revision = revision;
        Script = script;
        TokenCondition = tokenCondition;
        CampaignId = campaignId;
        AccountId = accountId;
        ModOptions = modOptions;
        ModRapidTag = modRapidTag;
        MinHumans = minHumans;
        MaxHumans = maxHumans;
        IsScriptMission = isScriptMission;
        MissionRunCount = missionRunCount;
        IsDeleted = isDeleted;
        ManualDependencies = manualDependencies;
        Rating = rating;
        Difficulty = difficulty;
        IsCoop = isCoop;
        ForumThreadId = forumThreadId;
        FeaturedOrder = featuredOrder;
        RatingPollId = ratingPollId;
        DifficultyRatingPollId = difficultyRatingPollId;
        RequiredForMultiplayer = requiredForMultiplayer;
        _authorName = authorName;
    }

    private Mission() { } // For EF Core

    public string MinToMaxHumansString
    {
        get
        {
            if (MinHumans != MaxHumans) return string.Format("{0} to {1}", MinHumans, MaxHumans);
            return MinHumans.ToString();
        }
    }

    public string NameWithVersion
    {
        get
        {
            if (IsScriptMission) return Name;
            return string.Format("{0} r{1}", Name, Revision);
        }
    }

    public string SanitizedFileName
    {
        get
        {
            var fileName = NameWithVersion;
            foreach (var character in Path.GetInvalidFileNameChars()) fileName = fileName.Replace(character, '_');
            return fileName + ".sdz";
        }
    }

    public List<string> GetPseudoTags()
    {
        var tags = new List<string>();
        if (MinHumans < 2) tags.Add("Singleplayer");
        if (MaxHumans > 1 && IsCoop) tags.Add("Coop");
        if (MaxHumans > 1 && !IsCoop) tags.Add("Adversarial");
        return tags;
    }

    public static string GetNameWithoutVersion(string missionName)
    {
        return Regex.Replace(missionName, " r[0-9]+", "");
    }
}