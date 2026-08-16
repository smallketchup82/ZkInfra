using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class PlayerCampaignVar : Entity<Guid>
{
    private int AccountID { get; set; }
    private int CampaignID { get; set; }
    private int VarID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid CampaignId { get; private set; }
    public Guid VarId { get; private set; }
    public string Value { get; private set; }

    public PlayerCampaignVar(Guid id, AccountId accountId, Guid campaignId, Guid varId, string value) : base(id)
    {
        AccountId = accountId;
        CampaignId = campaignId;
        VarId = varId;
        Value = value;
    }

    private PlayerCampaignVar() { } // For EF Core
}
