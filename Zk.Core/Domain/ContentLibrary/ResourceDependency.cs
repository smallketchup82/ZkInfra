using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.ContentLibrary;

public sealed class ResourceDependency : Entity<Guid>
{
    public Guid ResourceId { get; private set; }
    public string NeedsInternalName { get; private set; } = string.Empty;

    private ResourceDependency() { }
}