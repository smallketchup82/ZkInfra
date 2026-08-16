using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Factions;

public class Faction : Entity<Guid>
{
    private int FactionID { get; set; }

    public string Name { get; private set; }
    public string Shortcut { get; private set; }
    public string Color { get; private set; }
    public bool IsDeleted { get; private set; }
    public double Metal { get; private set; }
    public double Dropships { get; private set; }
    public double Bombers { get; private set; }
    public string SecretTopic { get; private set; }
    public double EnergyProducedLastTurn { get; set; }
    public double EnergyDemandLastTurn { get; private set; }
    public double Warps { get; private set; }
    public double VictoryPoints { get; set; }

    public Faction(Guid id, string name, string shortcut, string color, bool isDeleted, double metal, double dropships, 
                   double bombers, string secretTopic, double energyProducedLastTurn, double energyDemandLastTurn, 
                   double warps, double victoryPoints) : base(id)
    {
        Name = name;
        Shortcut = shortcut;
        Color = color;
        IsDeleted = isDeleted;
        Metal = metal;
        Dropships = dropships;
        Bombers = bombers;
        SecretTopic = secretTopic;
        EnergyProducedLastTurn = energyProducedLastTurn;
        EnergyDemandLastTurn = energyDemandLastTurn;
        Warps = warps;
        VictoryPoints = victoryPoints;
    }

    private Faction() { } // For EF Core

    public string GetImageUrl() => string.Format("/img/factions/{0}.png", Shortcut);
    public string GetShipImageUrl() => string.Format("/img/factions/{0}_ship.png", Shortcut);

    public static string FactionColor(Faction fac)
    {
        if (fac == null) return "";
        return fac.Color;
    }

    public void SpendDropships(double count) => Dropships -= count;
    public void ProduceDropships(double count) => Dropships += count;
    public void SpendMetal(double count) => Metal -= count;
    public void ProduceMetal(double count) => Metal += count;
    public void ProduceWarps(double count) => Warps += count;
    public void SpendWarps(double count) => Warps -= count;
    public void SpendBombers(double count) => Bombers -= count;
    public void ProduceBombers(double count) => Bombers += count;

    public override string ToString() => Name;
}