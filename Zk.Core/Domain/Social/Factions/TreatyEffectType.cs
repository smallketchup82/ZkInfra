using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Factions;

public class TreatyEffectType : Entity<Guid>
{
    private int EffectTypeID { get; set; }

    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool HasValue { get; private set; }
    public double? MinValue { get; private set; }
    public double? MaxValue { get; private set; }
    public bool IsPlanetBased { get; private set; }
    public bool IsOneTimeOnly { get; private set; }
    public bool? EffectBalanceSameSide { get; private set; }
    public bool? EffectPreventInfluenceSpread { get; private set; }
    public bool? EffectPreventDropshipAttack { get; private set; }
    public bool? EffectPreventBomberAttack { get; private set; }
    public bool? EffectAllowDropshipPass { get; private set; }
    public bool? EffectAllowBomberPass { get; private set; }
    public bool? EffectGiveMetal { get; private set; }
    public bool? EffectGiveDropships { get; private set; }
    public bool? EffectGiveBombers { get; private set; }
    public bool? EffectGiveEnergy { get; private set; }
    public bool? EffectShareTechs { get; private set; }
    public bool? EffectGiveWarps { get; private set; }
    public bool? EffectPreventIngamePwStructureDestruction { get; private set; }
    public bool? EffectGiveInfluence { get; private set; }
    public bool? EffectGiveVictoryPoints { get; private set; }

    public TreatyEffectType(Guid id, string name, string description, bool hasValue, double? minValue, double? maxValue, 
                            bool isPlanetBased, bool isOneTimeOnly, bool? effectBalanceSameSide, bool? effectPreventInfluenceSpread, 
                            bool? effectPreventDropshipAttack, bool? effectPreventBomberAttack, bool? effectAllowDropshipPass, 
                            bool? effectAllowBomberPass, bool? effectGiveMetal, bool? effectGiveDropships, bool? effectGiveBombers, 
                            bool? effectGiveEnergy, bool? effectShareTechs, bool? effectGiveWarps, 
                            bool? effectPreventIngamePwStructureDestruction, bool? effectGiveInfluence, bool? effectGiveVictoryPoints) : base(id)
    {
        Name = name;
        Description = description;
        HasValue = hasValue;
        MinValue = minValue;
        MaxValue = maxValue;
        IsPlanetBased = isPlanetBased;
        IsOneTimeOnly = isOneTimeOnly;
        EffectBalanceSameSide = effectBalanceSameSide;
        EffectPreventInfluenceSpread = effectPreventInfluenceSpread;
        EffectPreventDropshipAttack = effectPreventDropshipAttack;
        EffectPreventBomberAttack = effectPreventBomberAttack;
        EffectAllowDropshipPass = effectAllowDropshipPass;
        EffectAllowBomberPass = effectAllowBomberPass;
        EffectGiveMetal = effectGiveMetal;
        EffectGiveDropships = effectGiveDropships;
        EffectGiveBombers = effectGiveBombers;
        EffectGiveEnergy = effectGiveEnergy;
        EffectShareTechs = effectShareTechs;
        EffectGiveWarps = effectGiveWarps;
        EffectPreventIngamePwStructureDestruction = effectPreventIngamePwStructureDestruction;
        EffectGiveInfluence = effectGiveInfluence;
        EffectGiveVictoryPoints = effectGiveVictoryPoints;
    }

    private TreatyEffectType() { } // For EF Core
}