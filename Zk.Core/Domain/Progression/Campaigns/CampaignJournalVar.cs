using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignJournalVar : Entity<Guid>
{
    private int CampaignID { get; set; }
    private int JournalID { get; set; }
    private int RequiredVarID { get; set; }

    public Guid CampaignId { get; private set; }
    public Guid JournalId { get; private set; }
    public Guid RequiredVarId { get; private set; }
    public string RequiredValue { get; private set; }

    public CampaignJournalVar(Guid id, Guid campaignId, Guid journalId, Guid requiredVarId, string requiredValue) : base(id)
    {
        CampaignId = campaignId;
        JournalId = journalId;
        RequiredVarId = requiredVarId;
        RequiredValue = requiredValue;
    }

    private CampaignJournalVar() { } // For EF Core
}
