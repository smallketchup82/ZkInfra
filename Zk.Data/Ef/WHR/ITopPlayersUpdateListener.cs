namespace Zk.Data.Ef.WHR
{
    public interface ITopPlayersUpdateListener
    {
        void TopPlayersUpdated(IEnumerable<Account.Account> players);
    }
}
