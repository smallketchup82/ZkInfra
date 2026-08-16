using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.PlanetWars;

public sealed class PlayerMetagameProfile : Entity<Guid>
{
    public AccountId AccountId { get; private set; }
    public double PwDropshipsProduced { get; private set; }
    public double PwDropshipsUsed { get; private set; }
    public double PwBombersProduced { get; private set; }
    public double PwBombersUsed { get; private set; }
    public double PwMetalProduced { get; private set; }
    public double PwMetalUsed { get; private set; }
    public double PwWarpProduced { get; private set; }
    public double PwWarpUsed { get; private set; }
    public double PwAttackPoints { get; private set; }
    public int PwAttackCharges { get; private set; }
    public DateTime? PwLastChargeChange { get; private set; }

    private int AccountID { get; set; }

    private PlayerMetagameProfile() { }
}
