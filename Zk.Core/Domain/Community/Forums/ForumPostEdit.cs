using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Community.Forums;

public sealed class ForumPostEdit : Entity<Guid>
{
    public Guid ForumPostId { get; private set; }
    public AccountId EditorAccountId { get; private set; }
    public string OriginalText { get; private set; } = string.Empty;
    public string NewText { get; private set; } = string.Empty;
    public DateTime EditTime { get; private set; }

    private int ForumPostEditID { get; set; }
    private int ForumPostID { get; set; }
    private int EditorAccountID { get; set; }

    private ForumPostEdit() { }
}
