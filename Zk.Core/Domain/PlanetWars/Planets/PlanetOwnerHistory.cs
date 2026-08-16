using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.PlanetWars.Planets;

public sealed class PlanetOwnerHistory : Entity<Guid>
{
    public Guid PlanetId { get; private set; }
    public int Turn { get; private set; }
    public AccountId? OwnerAccountId { get; private set; }
    public Guid? OwnerClanId { get; private set; }
    public Guid? OwnerFactionId { get; private set; }

    private int PlanetID { get; set; }
    private int? OwnerAccountID { get; set; }
    private int? OwnerClanID { get; set; }
    private int? OwnerFactionID { get; set; }

    private PlanetOwnerHistory() { }
}