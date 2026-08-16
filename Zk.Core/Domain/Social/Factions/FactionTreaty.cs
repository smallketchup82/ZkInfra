using System;
using System.Collections.Generic;
using System.Linq;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Social.Factions;

public class FactionTreaty : Entity<Guid>
{
    private int FactionTreatyID { get; set; }
    private int ProposingFactionID { get; set; }
    private int ProposingAccountID { get; set; }
    private int AcceptingFactionID { get; set; }
    private int? AcceptedAccountID { get; set; }

    public Guid ProposingFactionId { get; private set; }
    public AccountId ProposingAccountId { get; private set; }
    public Guid AcceptingFactionId { get; private set; }
    public AccountId? AcceptedAccountId { get; private set; }
    public int? TurnsRemaining { get; private set; }
    public int? ProposingFactionGuarantee { get; private set; }
    public int? AcceptingFactionGuarantee { get; private set; }
    public TreatyState TreatyState { get; set; }
    public TreatyUnableToTradeMode TreatyUnableToTradeMode { get; set; }
    public int? TurnsTotal { get; private set; }
    public string TreatyNote { get; private set; }

    public FactionTreaty(Guid id, Guid proposingFactionId, AccountId proposingAccountId, Guid acceptingFactionId, 
                         AccountId? acceptedAccountId, int? turnsRemaining, int? proposingFactionGuarantee, 
                         int? acceptingFactionGuarantee, TreatyState treatyState, TreatyUnableToTradeMode treatyUnableToTradeMode, 
                         int? turnsTotal, string treatyNote) : base(id)
    {
        ProposingFactionId = proposingFactionId;
        ProposingAccountId = proposingAccountId;
        AcceptingFactionId = acceptingFactionId;
        AcceptedAccountId = acceptedAccountId;
        TurnsRemaining = turnsRemaining;
        ProposingFactionGuarantee = proposingFactionGuarantee;
        AcceptingFactionGuarantee = acceptingFactionGuarantee;
        TreatyState = treatyState;
        TreatyUnableToTradeMode = treatyUnableToTradeMode;
        TurnsTotal = turnsTotal;
        TreatyNote = treatyNote;
    }

    private FactionTreaty() { } // For EF Core

    public bool CanCancel(AccountId accountId, Guid? accountFactionId)
    {
        if (ProposingFactionId == accountFactionId || AcceptingFactionId == accountFactionId) return true;
        return false;
    }

    public override string ToString() => "TR" + Id;

    public bool CanAccept(AccountId accountId, Guid? accountFactionId)
    {
        if (TreatyState == TreatyState.Proposed && AcceptingFactionId == accountFactionId) return true;
        return false;
    }

    public bool StoreGuarantee(Faction proposingFaction, Faction acceptingFaction)
    {
        var propMetal = ProposingFactionGuarantee ?? 0;
        var acceptMetal = AcceptingFactionGuarantee ?? 0;
        if (proposingFaction.Metal >= propMetal && acceptingFaction.Metal >= acceptMetal)
        {
            proposingFaction.SpendMetal(propMetal);
            acceptingFaction.SpendMetal(acceptMetal);
            return true;
        }
        return false;
    }

    public void CancelTreaty(Guid cancellingFactionId, Faction proposingFaction, Faction acceptingFaction)
    {
        bool wasAccepted = TreatyState == TreatyState.Accepted;
        TreatyState = TreatyState.Cancelled;

        if (wasAccepted)
        {
            if (cancellingFactionId == AcceptingFactionId)
            {
                proposingFaction.ProduceMetal(AcceptingFactionGuarantee ?? 0);
                proposingFaction.ProduceMetal(ProposingFactionGuarantee ?? 0);
            }
            else
            {
                acceptingFaction.ProduceMetal(AcceptingFactionGuarantee ?? 0);
                acceptingFaction.ProduceMetal(ProposingFactionGuarantee ?? 0);
            }
        }
    }

    public Faction? ProcessTrade(bool oneTimeOnly, Faction proposingFaction, Faction acceptingFaction, IEnumerable<(TreatyEffect Effect, TreatyEffectType Type)> effects)
    {
        var fac1 = proposingFaction;
        var fac2 = acceptingFaction;

        double metalFac1toFac2 = 0;
        double energyFac1toFac2 = 0;
        double dropshipsFac1toFac2 = 0;
        double bombersFac1toFac2 = 0;
        double warpsFac1toFac2 = 0;
        double victoryPointsFac1toFac2 = 0;

        foreach (var (te, tr) in effects.Where(x => x.Type.IsOneTimeOnly == oneTimeOnly))
        {
            if (tr.EffectGiveMetal == true)
            {
                if (fac1.Id == te.GivingFactionId) metalFac1toFac2 += te.Value ?? 0;
                else metalFac1toFac2 -= te.Value ?? 0;
            }
            if (tr.EffectGiveEnergy == true)
            {
                if (fac1.Id == te.GivingFactionId) energyFac1toFac2 += te.Value ?? 0;
                else energyFac1toFac2 -= te.Value ?? 0;
            }
            if (tr.EffectGiveDropships == true)
            {
                if (fac1.Id == te.GivingFactionId) dropshipsFac1toFac2 += te.Value ?? 0;
                else dropshipsFac1toFac2 -= te.Value ?? 0;
            }
            if (tr.EffectGiveBombers == true)
            {
                if (fac1.Id == te.GivingFactionId) bombersFac1toFac2 += te.Value ?? 0;
                else bombersFac1toFac2 -= te.Value ?? 0;
            }
            if (tr.EffectGiveWarps == true)
            {
                if (fac1.Id == te.GivingFactionId) warpsFac1toFac2 += te.Value ?? 0;
                else warpsFac1toFac2 -= te.Value ?? 0;
            }
            if (tr.EffectGiveVictoryPoints == true)
            {
                if (fac1.Id == te.GivingFactionId) victoryPointsFac1toFac2 += te.Value ?? 0;
                else victoryPointsFac1toFac2 -= te.Value ?? 0;
            }
        }

        if (fac1.Metal < metalFac1toFac2) return fac1;
        if (fac2.Metal < -metalFac1toFac2) return fac2;
        if (fac1.EnergyProducedLastTurn < energyFac1toFac2) return fac1;
        if (fac2.EnergyProducedLastTurn < -energyFac1toFac2) return fac2;
        if (fac1.Dropships < dropshipsFac1toFac2) return fac1;
        if (fac2.Dropships < -dropshipsFac1toFac2) return fac2;
        if (fac1.Bombers < bombersFac1toFac2) return fac1;
        if (fac2.Bombers < -bombersFac1toFac2) return fac2;
        if (fac1.Warps < warpsFac1toFac2) return fac1;
        if (fac2.Warps < -warpsFac1toFac2) return fac2;
        if (fac1.VictoryPoints < victoryPointsFac1toFac2) return fac1;
        if (fac2.VictoryPoints < -victoryPointsFac1toFac2) return fac2;

        fac1.ProduceMetal(-metalFac1toFac2);
        fac2.ProduceMetal(metalFac1toFac2);
        fac1.EnergyProducedLastTurn -= energyFac1toFac2;
        fac2.EnergyProducedLastTurn += energyFac1toFac2;
        fac1.ProduceDropships(-dropshipsFac1toFac2);
        fac2.ProduceDropships(dropshipsFac1toFac2);
        fac1.ProduceBombers(-bombersFac1toFac2);
        fac2.ProduceBombers(bombersFac1toFac2);
        fac1.ProduceWarps(-warpsFac1toFac2);
        fac2.ProduceWarps(warpsFac1toFac2);
        fac1.VictoryPoints -= victoryPointsFac1toFac2;
        fac2.VictoryPoints += victoryPointsFac1toFac2;
        return null;
    }
}