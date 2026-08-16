namespace Zk.Core.Domain.Identity;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(AccountId id, CancellationToken cancellationToken = default);
    Task<Account?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<Account>> GetSmurfsAsync(Account account, CancellationToken cancellationToken = default);
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
    void Update(Account account);
    void Delete(Account account);
}