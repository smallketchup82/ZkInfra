using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignPlanetVar : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int PlanetID { get; set; }
    private int RequiredVarID { get; set; }

    public Guid CampaignId { get; private set; }
    public Guid PlanetId { get; private set; }
    public Guid RequiredVarId { get; private set; }
    public string RequiredValue { get; private set; }

    public CampaignPlanetVar(Guid id, Guid campaignId, Guid planetId, Guid requiredVarId, string requiredValue) : base(id)
    {
        CampaignId = campaignId;
        PlanetId = planetId;
        RequiredVarId = requiredVarId;
        RequiredValue = requiredValue;
    }

    private CampaignPlanetVar() { } // For EF Core
}
