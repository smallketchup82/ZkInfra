using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class ForumThread : Entity<Guid>
{
    public string Title { get; private set; } = string.Empty;
    public string WikiKey { get; private set; } = string.Empty;
    public DateTime Created { get; private set; }
    public AccountId? CreatedAccountId { get; private set; }
    public DateTime? LastPost { get; private set; }
    public AccountId? LastPostAccountId { get; private set; }
    public int PostCount { get; private set; }
    public int ViewCount { get; private set; }
    public bool IsLocked { get; private set; }
    public Guid? ForumCategoryId { get; private set; }
    public bool IsPinned { get; private set; }
    public Guid? RestrictedClanId { get; private set; }

    private int ForumThreadID { get; set; }
    private int? CreatedAccountID { get; set; }
    private int? LastPostAccountID { get; set; }
    private int? ForumCategoryID { get; set; }
    private int? RestrictedClanID { get; set; }

    private ForumThread() { }
}
