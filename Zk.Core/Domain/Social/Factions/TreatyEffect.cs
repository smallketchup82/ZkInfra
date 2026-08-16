using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Social.Factions;

public class TreatyEffect : Entity<Guid>
{
    private int TreatyEffectID { get; set; }
    private int FactionTreatyID { get; set; }
    private int EffectTypeID { get; set; }
    private int GivingFactionID { get; set; }
    private int ReceivingFactionID { get; set; }
    private int? PlanetID { get; set; }

    public Guid FactionTreatyId { get; private set; }
    public Guid EffectTypeId { get; private set; }
    public Guid GivingFactionId { get; private set; }
    public Guid ReceivingFactionId { get; private set; }
    public double? Value { get; private set; }
    public Guid? PlanetId { get; private set; }

    public TreatyEffect(Guid id, Guid factionTreatyId, Guid effectTypeId, Guid givingFactionId, Guid receivingFactionId, 
                        double? value, Guid? planetId) : base(id)
    {
        FactionTreatyId = factionTreatyId;
        EffectTypeId = effectTypeId;
        GivingFactionId = givingFactionId;
        ReceivingFactionId = receivingFactionId;
        Value = value;
        PlanetId = planetId;
    }

    private TreatyEffect() { } // For EF Core
}