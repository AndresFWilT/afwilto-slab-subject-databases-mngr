namespace Domain.Ports.Out;

public interface IPasswordVerifier
{
    bool Verify(string plaintext, string hash);
}
