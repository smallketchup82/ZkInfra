using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public sealed class PlayerCampaignJournalProgress : Entity<Guid>
{
    private int AccountID { get; set; }
    private int CampaignID { get; set; }
    private int JournalID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid CampaignId { get; private set; }
    public Guid JournalId { get; private set; }
    public bool IsUnlocked { get; private set; }

    public PlayerCampaignJournalProgress(Guid id, AccountId accountId, Guid campaignId, Guid journalId, bool isUnlocked) : base(id)
    {
        AccountId = accountId;
        CampaignId = campaignId;
        JournalId = journalId;
        IsUnlocked = isUnlocked;
    }

    private PlayerCampaignJournalProgress() { } // For EF Core
}
