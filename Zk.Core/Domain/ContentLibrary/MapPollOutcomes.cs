using Zk.Core.Domain.Common;
using Zk.Core.Enums; // Assume MapPollCategory lives here now

namespace Zk.Core.Domain.ContentLibrary;

public sealed class MapPollOutcomes : Entity<Guid>
{
    public MapPollCategory Category { get; private set; } // e.g., CasualTeams, Coop, FFA

    private int MapPollID { get; set; }
    private MapPollOutcomes () { }
}