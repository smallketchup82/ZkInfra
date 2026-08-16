using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Roles;

public class RoleType : Entity<Guid>
{
    private int RoleTypeID { get; set; }
    private int? RestrictFactionID { get; set; }

    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsClanOnly { get; private set; }
    public bool IsOnePersonOnly { get; private set; }
    public Guid? RestrictFactionId { get; private set; }
    public bool IsVoteable { get; private set; }
    public int PollDurationDays { get; private set; }
    public double RightDropshipQuota { get; private set; }
    public double RightBomberQuota { get; private set; }
    public double RightMetalQuota { get; private set; }
    public double RightWarpQuota { get; private set; }
    public bool RightDiplomacy { get; private set; }
    public bool RightEditTexts { get; private set; }
    public bool RightSetEnergyPriority { get; private set; }
    public bool RightKickPeople { get; private set; }
    public int DisplayOrder { get; private set; }

    public RoleType(Guid id, string name, string description, bool isClanOnly, bool isOnePersonOnly, Guid? restrictFactionId, 
                    bool isVoteable, int pollDurationDays, double rightDropshipQuota, double rightBomberQuota, 
                    double rightMetalQuota, double rightWarpQuota, bool rightDiplomacy, bool rightEditTexts, 
                    bool rightSetEnergyPriority, bool rightKickPeople, int displayOrder) : base(id)
    {
        Name = name;
        Description = description;
        IsClanOnly = isClanOnly;
        IsOnePersonOnly = isOnePersonOnly;
        RestrictFactionId = restrictFactionId;
        IsVoteable = isVoteable;
        PollDurationDays = pollDurationDays;
        RightDropshipQuota = rightDropshipQuota;
        RightBomberQuota = rightBomberQuota;
        RightMetalQuota = rightMetalQuota;
        RightWarpQuota = rightWarpQuota;
        RightDiplomacy = rightDiplomacy;
        RightEditTexts = rightEditTexts;
        RightSetEnergyPriority = rightSetEnergyPriority;
        RightKickPeople = rightKickPeople;
        DisplayOrder = displayOrder;
    }

    private RoleType() { } // For EF Core

    public override string ToString() => Name;
}