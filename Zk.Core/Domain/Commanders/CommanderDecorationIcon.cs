using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Commanders;

public sealed class CommanderDecorationIcon : Entity<Guid>
{
    public int IconPosition { get; private set; }
    public int IconType { get; private set; }
    public Guid DecorationUnlockId { get; private set; }

    private int DecorationUnlockID { get; set; }

    private CommanderDecorationIcon() { }
}
