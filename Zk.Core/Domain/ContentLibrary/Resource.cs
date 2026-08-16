using System.Security.AccessControl;
using Zk.Core.Domain.Common;
using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.ContentLibrary;

public sealed class Resource : Entity<Guid>
{
    // Identity & Categorization
    public string InternalName { get; private set; } = string.Empty;
    public ResourceType TypeId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;

    // Telemetry & Activity
    public DateTime? LastLinkCheck { get; private set; }
    public DateTime? LastChange { get; private set; }
    public int DownloadCount { get; private set; }
    public int NoLinkDownloadCount { get; private set; }

    // Map Specific Parameters
    public string MapTags { get; private set; } = string.Empty;
    public int? MapWidth { get; private set; }
    public int? MapHeight { get; private set; }
    public int? MapSizeSquared { get; private set; }
    public float? MapSizeRatio { get; private set; }

    // Map Topology Classification
    public bool? MapIsAssymetrical { get; private set; }
    public int? MapHills { get; private set; }      // 1=Flat, 2=Hills, 3=Mountains
    public int? MapWaterLevel { get; private set; } // 1=Land, 2=Mixed, 3=Sea

    // Supported Gameplay Modes
    public bool? MapIs1v1 { get; private set; }
    public bool? MapIsTeams { get; private set; }
    public bool? MapIsFfa { get; private set; }
    public bool? MapIsChickens { get; private set; }
    public bool? MapIsSpecial { get; private set; }
    public int? MapFfaMaxTeams { get; private set; }
    public MapSupportLevel MapSupportLevel { get; private set; }

    // External Integration Strings
    public string MapPlanetWarsIcon { get; private set; } = string.Empty;
    public string MapSpringieCommands { get; private set; } = string.Empty;
    public string RapidTag { get; private set; } = string.Empty;

    // Ratings & Poll Metrics
    public int? MapRatingCount { get; private set; }
    public int? MapRatingSum { get; private set; }
    public int? RatingPollId { get; private set; }

    // Bounded Cross-Context Relationships (Primitive Identifiers Only)
    public AccountId? TaggedByAccountId { get; private set; }
    public Guid? ForumThreadId { get; private set; }
    public Guid? MissionId { get; private set; }

    private int ResourceID { get; set; }
    private Resource() { }
}