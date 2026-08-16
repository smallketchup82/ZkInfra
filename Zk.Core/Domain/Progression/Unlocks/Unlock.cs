using System;
using Zk.Core.Domain.Common;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Progression.Unlocks;

public class Unlock : Entity<Guid>
{
    private int UnlockID { get; set; }

    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int NeededLevel { get; private set; }
    public string LimitForChassis { get; private set; }
    public UnlockTypes UnlockType { get; private set; }
    public Guid? RequiredUnlockId { get; private set; }
    public int MorphLevel { get; private set; }
    public int MaxModuleCount { get; private set; }
    public int? MetalCost { get; private set; }
    public string RequiredInstalledUnlockIDs { get; private set; }
    public int XpCost { get; private set; }
    public int? MetalCostMorph2 { get; private set; }
    public int? MetalCostMorph3 { get; private set; }
    public int? MetalCostMorph4 { get; private set; }
    public int? MetalCostMorph5 { get; private set; }
    public int? KudosCost { get; private set; }
    public bool? IsKudosOnly { get; private set; }

    public Guid? ParentUnlockId { get; private set; }
    public Guid? CommanderDecorationIconId { get; private set; }

    public Unlock(Guid id, string code, string name, string description, int neededLevel, string limitForChassis, 
                  UnlockTypes unlockType, Guid? requiredUnlockId, int morphLevel, int maxModuleCount, int? metalCost, 
                  string requiredInstalledUnlockIDs, int xpCost, int? metalCostMorph2, int? metalCostMorph3, 
                  int? metalCostMorph4, int? metalCostMorph5, int? kudosCost, bool? isKudosOnly, Guid? parentUnlockId, Guid? commanderDecorationIconId) : base(id)
    {
        Code = code;
        Name = name;
        Description = description;
        NeededLevel = neededLevel;
        LimitForChassis = limitForChassis;
        UnlockType = unlockType;
        RequiredUnlockId = requiredUnlockId;
        MorphLevel = morphLevel;
        MaxModuleCount = maxModuleCount;
        MetalCost = metalCost;
        RequiredInstalledUnlockIDs = requiredInstalledUnlockIDs;
        XpCost = xpCost;
        MetalCostMorph2 = metalCostMorph2;
        MetalCostMorph3 = metalCostMorph3;
        MetalCostMorph4 = metalCostMorph4;
        MetalCostMorph5 = metalCostMorph5;
        KudosCost = kudosCost;
        IsKudosOnly = isKudosOnly;
        ParentUnlockId = parentUnlockId;
        CommanderDecorationIconId = commanderDecorationIconId;
    }

    private Unlock() { } // For EF Core

    public string LabelColor
    {
        get
        {
            switch (UnlockType)
            {
                case UnlockTypes.Chassis:
                    return "#00FF00";
                case UnlockTypes.Module:
                    return "#00FFFF";
                case UnlockTypes.Unit:
                    return "#FFFF00";
                case UnlockTypes.Weapon:
                case UnlockTypes.WeaponBoth:
                    return "#FF0000";
                case UnlockTypes.WeaponManualFire:
                    return "#FFA500";
                case UnlockTypes.Decoration:
                    return "#FF00FF";
            }
            return "#FFFFFF";
        }
    }

    public string ImageUrl => string.Format("/img/avatars/{0}.png", Code);
}