using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Commanders;

public sealed class CommanderModule : Entity<Guid>
{
    public Guid CommanderId { get; private set; }
    public Guid SlotId { get; private set; }
    public Guid ModuleUnlockId { get; private set; }

    private int CommanderID { get; set; }
    private int SlotID { get; set; }
    private int ModuleUnlockID { get; set; }

    private CommanderModule() { }
}
