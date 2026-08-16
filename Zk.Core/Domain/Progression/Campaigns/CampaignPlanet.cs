using System;
using System.Drawing;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignPlanet : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int PlanetID { get; set; }
    private int MissionID { get; set; }

    public Guid CampaignId { get; private set; }
    public string Name { get; private set; }
    public Guid MissionId { get; private set; }
    public double X { get; private set; }
    public double Y { get; private set; }
    public bool IsSkirmish { get; private set; }
    public string Description { get; private set; }
    public string DescriptionStory { get; private set; }
    public bool StartsUnlocked { get; private set; }
    public bool HideIfLocked { get; private set; }
    public string DisplayedMap { get; private set; }

    public const double OverlayRatio = 2.25;

    public CampaignPlanet(Guid id, Guid campaignId, string name, Guid missionId, double x, double y, bool isSkirmish, 
                          string description, string descriptionStory, bool startsUnlocked, bool hideIfLocked, string displayedMap) : base(id)
    {
        CampaignId = campaignId;
        Name = name;
        MissionId = missionId;
        X = x;
        Y = y;
        IsSkirmish = isSkirmish;
        Description = description;
        DescriptionStory = descriptionStory;
        StartsUnlocked = startsUnlocked;
        HideIfLocked = hideIfLocked;
        DisplayedMap = displayedMap;
    }

    private CampaignPlanet() { } // For EF Core

    public override string ToString() => Name;

    public string GetColor(bool isUnlocked, bool isCompleted)
    {
        if (isCompleted) return "#00FF88";
        if (isUnlocked) return "#FFFFFF";
        return "#808080";
    }

    public Rectangle PlanetOverlayRectangle(int mapWidth, int mapHeight)
    {
        var w = 32 * OverlayRatio;
        var xp = (int)(X * mapWidth);
        var yp = (int)(Y * mapHeight);
        return new Rectangle((int)(xp - w / 2), (int)(yp - w / 2), (int)w, (int)w);
    }

    public Rectangle PlanetRectangle(int mapWidth, int mapHeight)
    {
        var w = 32;
        var xp = (int)(X * mapWidth);
        var yp = (int)(Y * mapHeight);
        return new Rectangle((int)(xp - w / 2), (int)(yp - w / 2), (int)w, (int)w);
    }

    public bool IsUnlocked(AccountId accountId)
    {
        if (StartsUnlocked) return true;
        return false;
    }

    public bool IsCompleted(AccountId accountId)
    {
        return false;
    }
}