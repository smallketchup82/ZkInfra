using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Social.Governance;

public class PollVote : Entity<Guid>
{
    private int AccountID { get; set; }
    private int PollID { get; set; }
    private int OptionID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid PollId { get; private set; }
    public Guid OptionId { get; private set; }

    public PollVote(Guid id, AccountId accountId, Guid pollId, Guid optionId) : base(id)
    {
        AccountId = accountId;
        PollId = pollId;
        OptionId = optionId;
    }

    private PollVote() { } // For EF Core
}