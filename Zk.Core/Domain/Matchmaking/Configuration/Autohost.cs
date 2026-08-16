using Zk.Core.Domain.Common;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Matchmaking.Configuration;

public sealed class Autohost : Entity<Guid>
{
    // Lobby Settings & Meta
    public string Title { get; private set; } = string.Empty;
    public AutohostMode AutohostMode { get; private set; }
    public string ModName { get; private set; } = string.Empty;
    public string MapName { get; private set; } = string.Empty;
    public MapSupportLevel MinimumMapSupportLevel { get; private set; }

    // Matchmaking Gateways & Filters
    public int InviteMmPlayers { get; private set; }
    public RatingCategory ApplicableRating { get; private set; } = RatingCategory.Casual;
    public bool CbalEnabled { get; private set; } = true;

    // Room Capacity Controls
    public int MaxPlayers { get; private set; }
    public int MaxEvenPlayers { get; private set; }

    // Player Entry Boundaries (Elo, Level, and Rank limits)
    public int MinElo { get; private set; } = int.MinValue;
    public int MaxElo { get; private set; } = int.MaxValue;
    public int MinLevel { get; private set; } = int.MinValue;
    public int MaxLevel { get; private set; } = int.MaxValue;
    public int MinRank { get; private set; } = int.MinValue;
    public int MaxRank { get; private set; } = int.MaxValue;

    private int AutohostID { get; set; }
    private Autohost() { }
}