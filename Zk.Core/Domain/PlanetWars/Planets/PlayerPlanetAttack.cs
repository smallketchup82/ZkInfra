using System;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;

namespace Zk.Core.Domain.PlanetWars.Planets;

public class PlayerPlanetAttack : Entity<Guid>
{
    private int PlanetID { get; set; }
    private int AccountID { get; set; }

    public Guid PlanetId { get; private set; }
    public AccountId AccountId { get; private set; }
    public double AttackPoints { get; private set; }

    public PlayerPlanetAttack(Guid id, Guid planetId, AccountId accountId, double attackPoints) : base(id)
    {
        PlanetId = planetId;
        AccountId = accountId;
        AttackPoints = attackPoints;
    }

    private PlayerPlanetAttack() { } // For EF Core
}
