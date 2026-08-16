using System.ComponentModel;

namespace Zk.Core.Domain.PlanetWars;

public enum PlanetWarsModes
{
    [Description("offline")]
    AllOffline = 0,
    [Description("pre-game")]
    PreGame = 1,
    [Description("running")]
    Running = 2
}
