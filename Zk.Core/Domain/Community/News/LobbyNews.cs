using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.News;

public sealed class LobbyNews : Entity<Guid>
{
    public DateTime? EventTime { get; private set; }
    public DateTime Created { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Text { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public string? ImageExtension { get; private set; }
    public int? PinnedOrder { get; private set; }
    public AccountId AuthorAccountId { get; private set; }

    public string? ImageRelativeUrl => ImageExtension == null ? null : $"/img/lobbynews/{LobbyNewsID}{ImageExtension}";

    private int LobbyNewsID { get; set; }
    private int AuthorAccountID { get; set; }

    private LobbyNews() { }
}