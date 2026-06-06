using Domain.Ports.Out;

namespace Adapters.Out.Auth;

public sealed class BcryptPasswordVerifier : IPasswordVerifier
{
    public bool Verify(string plaintext, string hash) =>
        BCrypt.Net.BCrypt.Verify(plaintext, hash);
}
