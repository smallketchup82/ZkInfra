using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Campaigns;

public class CampaignEvent : Entity<Guid>
{
    private int EventID { get; set; }
    private int AccountID { get; set; }
    private int CampaignID { get; set; }
    private int? PlanetID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid CampaignId { get; private set; }
    public Guid? PlanetId { get; private set; }
    public string Text { get; private set; }
    public DateTime Time { get; private set; }
    public string PlainText { get; private set; }

    public CampaignEvent(Guid id, AccountId accountId, Guid campaignId, Guid? planetId, string text, DateTime time, string plainText) : base(id)
    {
        AccountId = accountId;
        CampaignId = campaignId;
        PlanetId = planetId;
        Text = text;
        Time = time;
        PlainText = plainText;
    }

    private CampaignEvent() { } // For EF Core
}
