using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Community.Search;

public sealed class ForumPostWord : Entity<Guid>
{
    public Guid WordId { get; private set; }
    public Guid ForumPostId { get; private set; }
    public int Count { get; private set; }

    private int WordID { get; set; }
    private int ForumPostID { get; set; }

    private ForumPostWord() { }
}