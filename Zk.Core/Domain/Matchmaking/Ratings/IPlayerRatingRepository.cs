using Zk.Core.Domain.Identity;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Matchmaking.Ratings;

public interface IPlayerRatingRepository
{
    Task<PlayerRating?> GetByAccountAndCategoryAsync(AccountId accountId, RatingCategory category, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlayerRating>> GetRatingsByAccountAsync(AccountId accountId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlayerRating>> GetTopRankedPlayersAsync(RatingCategory category, int limit, CancellationToken cancellationToken = default);

    Task AddAsync(PlayerRating playerRating, CancellationToken cancellationToken = default);

    void Update(PlayerRating playerRating);

    void Delete(PlayerRating playerRating);
}