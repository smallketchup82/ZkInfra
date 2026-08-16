using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Community.Communications;

public sealed class LobbyChannelTopic : Entity<string>
{
    public string Topic { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public DateTime SetDate { get; private set; }

    private LobbyChannelTopic() : base(string.Empty) { }
}