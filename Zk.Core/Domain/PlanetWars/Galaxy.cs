using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.PlanetWars;

public sealed class Galaxy : Entity<Guid>
{
    public DateTime? Started { get; private set; }
    public int Turn { get; private set; }
    public string ImageName { get; private set; } = string.Empty;
    public bool IsDirty { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool IsDefault { get; private set; }
    public int AttackerSideCounter { get; private set; }
    public DateTime? AttackerSideChangeTime { get; private set; }
    public string MatchMakerState { get; private set; } = string.Empty;
    public DateTime? Ended { get; private set; }
    public string EndMessage { get; private set; } = string.Empty;
    public Guid? WinnerFactionId { get; private set; }

    private int GalaxyID { get; set; }
    private int? WinnerFactionID { get; set; }

    private Galaxy() { }
}