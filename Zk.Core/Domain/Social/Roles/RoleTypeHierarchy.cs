using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Roles;

public class RoleTypeHierarchy : Entity<Guid>
{
    private int MasterRoleTypeID { get; set; }
    private int SlaveRoleTypeID { get; set; }

    public Guid MasterRoleTypeId { get; private set; }
    public Guid SlaveRoleTypeId { get; private set; }
    public bool CanAppoint { get; private set; }
    public bool CanRecall { get; private set; }

    public RoleTypeHierarchy(Guid id, Guid masterRoleTypeId, Guid slaveRoleTypeId, bool canAppoint, bool canRecall) : base(id)
    {
        MasterRoleTypeId = masterRoleTypeId;
        SlaveRoleTypeId = slaveRoleTypeId;
        CanAppoint = canAppoint;
        CanRecall = canRecall;
    }

    private RoleTypeHierarchy() { } // For EF Core
}