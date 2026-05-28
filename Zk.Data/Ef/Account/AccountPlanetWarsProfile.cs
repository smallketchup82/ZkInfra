using System.ComponentModel.DataAnnotations;

namespace Zk.Data.Ef.Account;

public class AccountPlanetWarsProfile
{
    [Key]
    public int AccountID { get; set; }
    public Account Account { get; set; } = null!;

    public double PwDropshipsProduced { get; set; }
    public double PwDropshipsUsed { get; set; }
    public double PwBombersProduced { get; set; }
    public double PwBombersUsed { get; set; }
    public double PwMetalProduced { get; set; }
    public double PwMetalUsed { get; set; }
    public double PwWarpProduced { get; set; }
    public double PwWarpUsed { get; set; }
    public double PwAttackPoints { get; set; }
    public int PwAttackCharges { get; set; }
    public DateTime? PwLastChargeChange { get; set; }
}