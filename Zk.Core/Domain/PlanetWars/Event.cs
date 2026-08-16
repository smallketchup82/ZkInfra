using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.PlanetWars;

public sealed class Event : Entity<Guid>
{
    public string Text { get; private set; } = string.Empty;
    public DateTime Time { get; private set; }
    public int Turn { get; private set; }
    public string PlainText { get; private set; } = string.Empty;

    private int EventID { get; set; }

    private Event() { }
}
