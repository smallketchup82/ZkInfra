using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignLink : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int PlanetToUnlockID { get; set; }
    private int UnlockingPlanetID { get; set; }

    public Guid CampaignId { get; private set; }
    public Guid PlanetToUnlockId { get; private set; }
    public Guid UnlockingPlanetId { get; private set; }

    public CampaignLink(Guid id, Guid campaignId, Guid planetToUnlockId, Guid unlockingPlanetId) : base(id)
    {
        CampaignId = campaignId;
        PlanetToUnlockId = planetToUnlockId;
        UnlockingPlanetId = unlockingPlanetId;
    }

    private CampaignLink() { } // For EF Core
}
