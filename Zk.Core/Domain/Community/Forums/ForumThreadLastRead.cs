using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class ForumThreadLastRead : Entity<Guid>
{
    public Guid ForumThreadId { get; private set; }
    public AccountId AccountId { get; private set; }
    public DateTime? LastRead { get; private set; }
    public DateTime? LastPosted { get; private set; }

    private int ForumThreadID { get; set; }
    private int AccountID { get; set; }

    private ForumThreadLastRead() { }
}
