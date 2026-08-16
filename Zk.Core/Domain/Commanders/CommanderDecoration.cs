using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Commanders;

public sealed class CommanderDecoration : Entity<Guid>
{
    public Guid CommanderId { get; private set; }
    public Guid SlotId { get; private set; }
    public Guid DecorationUnlockId { get; private set; }

    private int CommanderID { get; set; }
    private int SlotID { get; set; }
    private int DecorationUnlockID { get; set; }

    private CommanderDecoration() { }
}
