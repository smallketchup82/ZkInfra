using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class ForumLastRead : Entity<Guid>
{
    public AccountId AccountId { get; private set; }
    public Guid ForumCategoryId { get; private set; }
    public DateTime? LastRead { get; private set; }

    private int AccountID { get; set; }
    private int ForumCategoryID { get; set; }

    private ForumLastRead() { }
}
