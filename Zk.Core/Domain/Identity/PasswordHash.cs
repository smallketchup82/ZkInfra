using System.Security.Cryptography;
using System.Text;
using Zk.Core.Domain.Common;

namespace Zk.Core.Domain.Identity;

public sealed class PasswordHash : ValueObject
{
    public string Value { get; private set; }

    public PasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Password hash cannot be empty.");
        Value = hash;
    }

    public bool Verify(string lobbyHashedPassword)
    {
        return !string.IsNullOrEmpty(lobbyHashedPassword) && BCrypt.Net.BCrypt.Verify(lobbyHashedPassword, Value);
    }

    public static PasswordHash CreateFromPlain(string passwordPlain)
    {
        if (string.IsNullOrWhiteSpace(passwordPlain))
            throw new ArgumentException("Password cannot be empty.");

        string lobbyHashed = HashLobbyPassword(passwordPlain);
        string bcryptHashed = BCrypt.Net.BCrypt.HashPassword(lobbyHashed, 4);
        return new PasswordHash(bcryptHashed);
    }

    public static string HashLobbyPassword(string pass)
    {
        using var md5 = MD5.Create();
        byte[] hashed = md5.ComputeHash(Encoding.ASCII.GetBytes(pass ?? ""));
        return Convert.ToBase64String(hashed);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}