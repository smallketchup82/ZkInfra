using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignVar : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int VarID { get; set; }

    public Guid CampaignId { get; private set; }
    public string KeyString { get; private set; }
    public string Description { get; private set; }

    public CampaignVar(Guid id, Guid campaignId, string keyString, string description) : base(id)
    {
        CampaignId = campaignId;
        KeyString = keyString;
        Description = description;
    }

    private CampaignVar() { } // For EF Core
}
