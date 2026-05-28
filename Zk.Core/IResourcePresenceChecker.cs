namespace Zk.Core
{
    public interface IResourcePresenceChecker: IDisposable
    {
        bool HasResource(string internalName);
    }
}