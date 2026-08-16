using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Identity.ValueObjects;

public sealed class Avatar : ValueObject
{
    public string AvatarName { get; private set; } = string.Empty;

    public Avatar(string avatarName)
    {
        if (string.IsNullOrWhiteSpace(avatarName))
            throw new ArgumentException("Avatar name cannot be empty.", nameof(avatarName));
        if (avatarName.Length > 50)
            throw new ArgumentException("Avatar name cannot exceed 50 characters.", nameof(avatarName));
        AvatarName = avatarName;
    }

    private Avatar() {}

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return AvatarName;
    }
}