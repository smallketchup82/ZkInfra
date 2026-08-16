using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class ForumPost : Entity<Guid>
{
    public AccountId AuthorAccountId { get; private set; }
    public DateTime Created { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public Guid ForumThreadId { get; private set; }
    public int Upvotes { get; private set; }
    public int Downvotes { get; private set; }

    private int ForumPostID { get; set; }
    private int AuthorAccountID { get; set; }
    private int ForumThreadID { get; set; }

    private ForumPost() { }
}
