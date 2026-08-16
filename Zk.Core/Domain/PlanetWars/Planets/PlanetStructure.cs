using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.PlanetWars.Planets;

public sealed class PlanetStructure : Entity<Guid>
{
    public Guid PlanetId { get; private set; }
    public Guid StructureTypeId { get; private set; }
    public AccountId? OwnerAccountId { get; private set; }
    public int? ActivationTurnCounter { get; private set; }
    public int? TurnsToActivateOverride { get; private set; }
    public EnergyPriority EnergyPriority { get; private set; }
    public bool IsActive { get; private set; }
    public Guid? TargetPlanetId { get; private set; }

    private int PlanetID { get; set; }
    private int StructureTypeID { get; set; }
    private int? OwnerAccountID { get; set; }
    private int? TargetPlanetID { get; set; }

    private PlanetStructure() { }
}