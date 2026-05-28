namespace Zk.Data
{
    public interface IEntityBeforeChange
    {
        void BeforeChange(ZkDataContext.ZkEntityEntry entry);
    }
}