using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.PlanetWars;

public sealed class StructureType : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string IngameUnitName { get; private set; } = string.Empty;
    public string MapIcon { get; private set; } = string.Empty;
    public string DisabledMapIcon { get; private set; } = string.Empty;
    public double? UpkeepEnergy { get; private set; }
    public int? TurnsToActivate { get; private set; }
    public int? TurnsToReactivate { get; private set; }
    public int? MetalToRushActivation { get; private set; }
    public int? RushActivationTime { get; private set; }

    public double? EffectDropshipProduction { get; private set; }
    public int? EffectDropshipCapacity { get; private set; }
    public double? EffectBomberProduction { get; private set; }
    public int? EffectBomberCapacity { get; private set; }
    public double? EffectInfluenceSpread { get; private set; }
    public Guid? EffectUnlockId { get; private set; }
    public double? EffectEnergyPerTurn { get; private set; }
    public bool? EffectIsVictoryPlanet { get; private set; }
    public double? EffectWarpProduction { get; private set; }
    public bool? EffectAllowShipTraversal { get; private set; }
    public double? EffectDropshipDefense { get; private set; }
    public double? EffectBomberDefense { get; private set; }
    public string EffectBots { get; private set; } = string.Empty;
    public bool? EffectBlocksInfluenceSpread { get; private set; }
    public bool? EffectBlocksJumpgate { get; private set; }
    public double? EffectRemoteInfluenceSpread { get; private set; }
    public bool? EffectCreateLink { get; private set; }
    public bool? EffectChangePlanetMap { get; private set; }
    public bool? EffectPlanetBuster { get; private set; }

    public double? EffectReduceBattleInfluenceGain { get; private set; }
    public double? EffectVictoryPointProduction { get; private set; }

    public double? EffectDisconnectedMetalMalus { get; private set; }

    public double? EffectDistanceMetalBonusMultiplier { get; private set; }
    public double? EffectDistanceMetalBonusMax { get; private set; }
    public double? EffectDistanceMetalBonusMin { get; private set; }

    public double? EffectPreventInfluenceDecayBelow { get; private set; }

    public bool? EffectBlocksBombers { get; private set; }
    public bool? EffectBlocksInvasion { get; private set; }

    public double Cost { get; private set; }
    public bool IsBuildable { get; private set; }
    public bool IsIngameDestructible { get; private set; }

    public bool IsIngameEvacuable { get; private set; }
    public bool IsBomberDestructible { get; private set; }
    public bool OwnerChangeDeletesThis { get; private set; }
    public bool OwnerChangeDisablesThis { get; private set; }

    public bool OwnerChangeWinsGame { get; private set; }
    public bool BattleDeletesThis { get; private set; }
    public bool IsSingleUse { get; private set; }
    public bool RequiresPlanetTarget { get; private set; }

    public string ImageUrl => $"/img/structures/{MapIcon}";

    private int StructureTypeID { get; set; }
    private int? EffectUnlockID { get; set; }

    private StructureType() { }
}