namespace Zk.Data
{
    public interface IEntityAfterChange
    {
        void AfterChange(ZkDataContext.ZkEntityEntry entry);
    }
}