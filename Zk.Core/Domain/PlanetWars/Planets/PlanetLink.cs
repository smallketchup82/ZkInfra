using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.PlanetWars.Planets;

public sealed class PlanetLink : Entity<Guid>
{
    public Guid PlanetId1 { get; private set; }
    public Guid PlanetId2 { get; private set; }
    public Guid GalaxyId { get; private set; }

    private int PlanetID1 { get; set; }
    private int PlanetID2 { get; set; }
    private int GalaxyID { get; set; }

    private PlanetLink() { }
}