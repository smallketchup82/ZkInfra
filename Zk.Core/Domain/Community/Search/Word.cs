using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Community.Search;

public sealed class Word : Entity<Guid>
{
    public string Text { get; private set; } = string.Empty;

    private int WordID { get; set; }

    private Word() { }
}