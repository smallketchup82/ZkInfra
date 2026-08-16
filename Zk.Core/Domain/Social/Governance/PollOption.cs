using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Governance;

public class PollOption : Entity<Guid>
{
    private int OptionID { get; set; }
    private int PollID { get; set; }

    public Guid PollId { get; private set; }
    public string OptionText { get; private set; }
    public int Votes { get; private set; }

    public PollOption(Guid id, Guid pollId, string optionText, int votes) : base(id)
    {
        PollId = pollId;
        OptionText = optionText;
        Votes = votes;
    }

    private PollOption() { } // For EF Core
}