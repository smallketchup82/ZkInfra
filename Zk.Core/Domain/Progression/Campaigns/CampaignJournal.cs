using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignJournal : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int JournalID { get; set; }
    private int? PlanetID { get; set; }

    public Guid CampaignId { get; private set; }
    public Guid? PlanetId { get; private set; }
    public bool UnlockOnPlanetUnlock { get; private set; }
    public bool UnlockOnPlanetCompletion { get; private set; }
    public bool StartsUnlocked { get; private set; }
    public string Title { get; private set; }
    public string Text { get; private set; }
    public string Category { get; private set; }

    public CampaignJournal(Guid id, Guid campaignId, Guid? planetId, bool unlockOnPlanetUnlock, bool unlockOnPlanetCompletion, 
                           bool startsUnlocked, string title, string text, string category) : base(id)
    {
        CampaignId = campaignId;
        PlanetId = planetId;
        UnlockOnPlanetUnlock = unlockOnPlanetUnlock;
        UnlockOnPlanetCompletion = unlockOnPlanetCompletion;
        StartsUnlocked = startsUnlocked;
        Title = title;
        Text = text;
        Category = category;
    }

    private CampaignJournal() { } // For EF Core

    public override string ToString() => Title;

    public bool IsUnlocked(bool isPlanetCompleted, bool isPlanetUnlocked)
    {
        if (StartsUnlocked) return true;
        if (isPlanetCompleted && UnlockOnPlanetCompletion) return true;
        if (isPlanetUnlocked && UnlockOnPlanetUnlock) return true;
        return false;
    }
}
