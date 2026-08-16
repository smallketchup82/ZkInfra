using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.ContentLibrary;

public sealed class ResourceContentFile : Entity<Guid>
{
    public Guid ResourceId { get; private set; }

    public string Md5 { get; private set; } = string.Empty;
    public int Length { get; private set; }
    public string FileName { get; private set; } = string.Empty;

    public string Links { get; private set; } = string.Empty;
    public int LinkCount { get; private set; }

    private ResourceContentFile() { }
}