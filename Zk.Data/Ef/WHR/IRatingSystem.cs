using Zk.Core.ISpringieService;

namespace Zk.Data.Ef.WHR
{
    public interface IRatingSystem
    {

        void ProcessBattle(SpringBattle battle);

        PlayerRating GetPlayerRating(int accountID);

        Dictionary<DateTime, float> GetPlayerRatingHistory(int accountID);

        float GetAverageRecentWinChance(int AccountID);

        List<Account.Account> GetTopPlayers(int count);

        List<Account.Account> GetTopPlayers(int count, Func<Account.Account, bool> selector);

        List<Account.Account> GetTopPlayersIn(int count, Dictionary<int, Account.Account> accounts);

        List<float> PredictOutcome(IEnumerable<IEnumerable<Account.Account>> teams, DateTime time);
        
        void AddTopPlayerUpdateListener(ITopPlayersUpdateListener listener, int topX);
        
        void RemoveTopPlayerUpdateListener(ITopPlayersUpdateListener listener, int topX);

        RankBracket GetPercentileBracket(int rank);

        RatingCategory GetRatingCategory();

        int GetActivePlayers();

        event EventHandler<RatingUpdate> RatingsUpdated;
    }
}
