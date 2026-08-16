using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class AccountForumVote : Entity<Guid>
{
    public AccountId AccountId { get; private set; }
    public Guid ForumPostId { get; private set; }
    public int Vote { get; private set; }

    private int AccountID { get; set; }
    private int ForumPostID { get; set; }

    private AccountForumVote() { }
}