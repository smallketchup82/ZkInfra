using System.Runtime.InteropServices;

namespace Zk.Core.UnitSyncLib
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct StartPos
    {
        public int x;
        public int z;
    }
}