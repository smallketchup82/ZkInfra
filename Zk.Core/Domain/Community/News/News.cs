using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.News;

public sealed class News : Entity<Guid>
{
    public DateTime Created { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Text { get; private set; } = string.Empty;
    public AccountId AuthorAccountId { get; private set; }
    public DateTime HeadlineUntil { get; private set; }
    public Guid ForumThreadId { get; private set; }
    public int? SpringForumPostId { get; private set; }
    public string? ImageExtension { get; private set; }
    public string? ImageContentType { get; private set; }
    public int? ImageLength { get; private set; }

    public string? ImageRelativeUrl => ImageExtension == null ? null : $"/img/news/{NewsID}{ImageExtension}";
    public string? ThumbRelativeUrl => ImageExtension == null ? null : $"/img/news/{NewsID}_thumb{ImageExtension}";

    private int NewsID { get; set; }
    private int AuthorAccountID { get; set; }
    private int ForumThreadID { get; set; }

    private News() { }
}