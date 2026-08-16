using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Commanders;

public sealed class CommanderDecorationSlot : Entity<Guid>
{
    private int CommanderDecorationSlotID { get; set; }

    private CommanderDecorationSlot() { }
}
