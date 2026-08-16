using System;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Progression.Campaigns;

public class Campaign : Entity<Guid>
{
    private int CampaignID { get; set; }

    public string Name { get; private set; }
    public string Description { get; private set; }
    public int MapWidth { get; private set; }
    public int MapHeight { get; private set; }
    public bool IsDirty { get; private set; }
    public bool? IsHidden { get; private set; }
    public string MapImageName { get; private set; }

    public Campaign(Guid id, string name, string description, int mapWidth, int mapHeight, bool isDirty, bool? isHidden, string mapImageName) : base(id)
    {
        Name = name;
        Description = description;
        MapWidth = mapWidth;
        MapHeight = mapHeight;
        IsDirty = isDirty;
        IsHidden = isHidden;
        MapImageName = mapImageName;
    }

    private Campaign() { } // For EF Core
}
