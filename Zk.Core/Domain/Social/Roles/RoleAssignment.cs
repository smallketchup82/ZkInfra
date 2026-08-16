using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.Social.Roles;

public class RoleAssignment : Entity<Guid>
{
    private int AccountID { get; set; }
    private int RoleTypeID { get; set; }
    private int? FactionID { get; set; }
    private int? ClanID { get; set; }

    public AccountId AccountId { get; private set; }
    public Guid RoleTypeId { get; private set; }
    public DateTime Inauguration { get; private set; }
    public Guid? FactionId { get; private set; }
    public Guid? ClanId { get; private set; }

    public RoleAssignment(Guid id, AccountId accountId, Guid roleTypeId, DateTime inauguration, Guid? factionId, Guid? clanId) : base(id)
    {
        AccountId = accountId;
        RoleTypeId = roleTypeId;
        Inauguration = inauguration;
        FactionId = factionId;
        ClanId = clanId;
    }

    private RoleAssignment() { } // For EF Core
}
