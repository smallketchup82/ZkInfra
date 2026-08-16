using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Social.Governance;

public class Poll : Entity<Guid>
{
    private int PollID { get; set; }
    private int? RoleTypeID { get; set; }
    private int? RoleTargetAccountID { get; set; }
    private int? RestrictFactionID { get; set; }
    private int? RestrictClanID { get; set; }
    private int? CreatedAccountID { get; set; }

    public string QuestionText { get; private set; }
    public bool IsAnonymous { get; private set; }
    public Guid? RoleTypeId { get; private set; }
    public AccountId? RoleTargetAccountId { get; private set; }
    public bool RoleIsRemoval { get; private set; }
    public Guid? RestrictFactionId { get; private set; }
    public Guid? RestrictClanId { get; private set; }
    public AccountId? CreatedAccountId { get; private set; }
    public DateTime? ExpireBy { get; private set; }
    public bool IsHeadline { get; private set; }
    public bool IsVisible { get; set; } = true;

    public Poll(Guid id, string questionText, bool isAnonymous, Guid? roleTypeId, AccountId? roleTargetAccountId, 
                bool roleIsRemoval, Guid? restrictFactionId, Guid? restrictClanId, AccountId? createdAccountId, 
                DateTime? expireBy, bool isHeadline, bool isVisible) : base(id)
    {
        QuestionText = questionText;
        IsAnonymous = isAnonymous;
        RoleTypeId = roleTypeId;
        RoleTargetAccountId = roleTargetAccountId;
        RoleIsRemoval = roleIsRemoval;
        RestrictFactionId = restrictFactionId;
        RestrictClanId = restrictClanId;
        CreatedAccountId = createdAccountId;
        ExpireBy = expireBy;
        IsHeadline = isHeadline;
        IsVisible = isVisible;
    }

    private Poll() { } // For EF Core
}