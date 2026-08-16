using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.PlanetWars.Planets;

public sealed class PlanetFaction : Entity<Guid>
{
    public Guid PlanetId { get; private set; }
    public Guid FactionId { get; private set; }
    public double Influence { get; private set; }
    public int Dropships { get; private set; }
    public DateTime? DropshipsLastAdded { get; private set; }

    private int PlanetID { get; set; }
    private int FactionID { get; set; }

    private PlanetFaction() { }
}