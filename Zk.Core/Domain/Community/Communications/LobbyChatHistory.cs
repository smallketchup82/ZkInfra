using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Community.Communications;

public sealed class LobbyChatHistory : Entity<Guid>
{
    public bool Ring { get; private set; }
    public SayPlace SayPlace { get; private set; }
    public string Target { get; private set; } = string.Empty;
    public string Text { get; private set; } = string.Empty;
    public DateTime Time { get; private set; }
    public string User { get; private set; } = string.Empty;
    public bool IsEmote { get; private set; }
    public SaySource? Source { get; private set; }

    private int LobbyChatHistoryID { get; set; }

    private LobbyChatHistory() { }
}