using Zk.Core.Domain.Common;
using Zk.Core.Enums;

namespace Zk.Core.Domain.ContentLibrary;

public sealed class MapPollOutcome : Entity<Guid>
{
    public MapPollCategory Category { get; private set; } // e.g., CasualTeams, Coop, FFA

    // Required for EF Core constructor hydration later
    private int MapPollID { get; set; }
    private MapPollOutcome() { }
}