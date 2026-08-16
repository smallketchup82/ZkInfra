using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class PlayerCampaignProgress : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int PlanetID { get; set; }
    private int AccountID { get; set; }

    public Guid CampaignId { get; private set; }
    public Guid PlanetId { get; private set; }
    public AccountId AccountId { get; private set; }
    public bool IsUnlocked { get; private set; }
    public bool IsCompleted { get; private set; }

    public PlayerCampaignProgress(Guid id, Guid campaignId, Guid planetId, AccountId accountId, bool isUnlocked, bool isCompleted) : base(id)
    {
        CampaignId = campaignId;
        PlanetId = planetId;
        AccountId = accountId;
        IsUnlocked = isUnlocked;
        IsCompleted = isCompleted;
    }

    private PlayerCampaignProgress() { } // For EF Core
}
