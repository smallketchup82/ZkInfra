using Zk.Core.Domain.Common;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Commanders;

public sealed class CommanderSlot : Entity<Guid>
{
    public int MorphLevel { get; private set; }
    public Guid? ChassisUnlockId { get; private set; }
    public UnlockTypes UnlockType { get; private set; }

    private int CommanderSlotID { get; set; }
    private int? ChassisID { get; set; }

    private CommanderSlot() { }
}
