using Zk.Core.Domain.Common;
using Zk.Core.Enums;

namespace Zk.Core.Domain.Identity.Entities;

public sealed class AccountRelation : Entity<Guid>
{
    public AccountId OwnerAccountId { get; private set; } = null!;
    public AccountId TargetAccountId { get; private set; } = null!;
    public Relation RelationType { get; private set; }

    public AccountRelation(Guid id, AccountId ownerAccountId, AccountId targetAccountId, Relation relationType) : base(id)
    {
        OwnerAccountId = ownerAccountId ?? throw new ArgumentNullException(nameof(ownerAccountId));
        TargetAccountId = targetAccountId ?? throw new ArgumentNullException(nameof(targetAccountId));

        if (ownerAccountId == targetAccountId)
            throw new ArgumentException("An account cannot have a relation with itself.");

        RelationType = relationType;
    }

    public void UpdateRelation(Relation newRelationType)
    {
        RelationType = newRelationType;
    }

    private AccountRelation() {}
}