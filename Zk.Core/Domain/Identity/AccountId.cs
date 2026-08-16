namespace Zk.Core.Domain.Identity;

public record AccountId(Guid Value)
{
    public static AccountId New() => new(Guid.NewGuid());
}