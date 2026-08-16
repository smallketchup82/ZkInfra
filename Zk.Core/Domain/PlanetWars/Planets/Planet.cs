using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.PlanetWars.Planets;

public sealed class Planet : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public double X { get; private set; }
    public double Y { get; private set; }
    public Guid? MapResourceId { get; private set; }
    public AccountId? OwnerAccountId { get; private set; }
    public Guid GalaxyId { get; private set; }
    public Guid? ForumThreadId { get; private set; }
    public Guid? OwnerFactionId { get; private set; }
    public int TeamSize { get; private set; }

    private int PlanetID { get; set; }
    private int? MapResourceID { get; set; }
    private int? OwnerAccountID { get; set; }
    private int GalaxyID { get; set; }
    private int? ForumThreadID { get; set; }
    private int? OwnerFactionID { get; set; }

    private Planet() { }
}