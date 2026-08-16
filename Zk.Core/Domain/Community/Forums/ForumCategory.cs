using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Community.Forums;

public enum ForumMode
{
    General = 0,
    News = 1,
    Maps = 2,
    Missions = 3,
    SpringBattles = 4,
    Clans = 5,
    Planets = 6,
    Wiki = 7,
    Archive = 8,
    GameModes = 9,
}

public sealed class ForumCategory : Entity<Guid>
{
    public string Title { get; private set; } = string.Empty;
    public Guid? ParentForumCategoryId { get; private set; }
    public int SortOrder { get; private set; }
    public bool IsLocked { get; private set; }
    public ForumMode ForumMode { get; private set; }

    private int ForumCategoryID { get; set; }
    private int? ParentForumCategoryID { get; set; }

    private ForumCategory() { }
}
