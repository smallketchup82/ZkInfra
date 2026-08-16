using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Progression.Unlocks;

public class PlayerUnlock : Entity<Guid>
{
    private int AccountID { get; set; }
    private int UnlockID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid UnlockId { get; private set; }
    public int Count { get; private set; }

    public PlayerUnlock(Guid id, AccountId accountId, Guid unlockId, int count) : base(id)
    {
        AccountId = accountId;
        UnlockId = unlockId;
        Count = count;
    }

    private PlayerUnlock() { } // For EF Core
}
