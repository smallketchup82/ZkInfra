using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.ContentLibrary;

public sealed class AccountMapBan : Entity<Guid>
{
    public AccountId AccountId { get; private set; }
    public Guid BannedMapResourceId { get; private set; }
    public int Rank { get; private set; } // Order of ban priority

    private AccountMapBan() { }
}