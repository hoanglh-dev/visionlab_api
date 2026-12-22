using System.Security.Cryptography;
using System.Text;
using Encoder = BusinessObject.Utilities.Encoder;

namespace VisionLab.Api.Tests;

public class EncoderTests
{
    [Fact]
    public void Password_hash_round_trips()
    {
        var hashed = Encoder.CreateHashPassword("correct horse battery staple");

        Assert.True(Encoder.VerifyPasswordHashed("correct horse battery staple", hashed.Salt, hashed.HashedPassword));
        Assert.False(Encoder.VerifyPasswordHashed("wrong password", hashed.Salt, hashed.HashedPassword));
    }

    [Fact]
    public void Bcrypt_hash_changes_each_time()
    {
        var first = Encoder.CreateHashPassword("same password");
        var second = Encoder.CreateHashPassword("same password");

        Assert.NotEqual(Convert.ToHexString(first.HashedPassword), Convert.ToHexString(second.HashedPassword));
        Assert.False(Encoder.NeedsRehash(first.HashedPassword));
    }

    [Fact]
    public void Legacy_sha256_hash_is_verified_and_flagged_for_rehash()
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        const string password = "old password";
        var combined = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
        var legacy = SHA256.HashData(combined);

        Assert.True(Encoder.VerifyPasswordHashed(password, salt, legacy));
        Assert.False(Encoder.VerifyPasswordHashed("wrong password", salt, legacy));
        Assert.True(Encoder.NeedsRehash(legacy));
    }

    [Fact]
    public void Random_password_honours_the_requested_length()
        => Assert.Equal(20, Encoder.GenerateRandomPassword(20).Length);

    [Fact]
    public void Random_password_uses_the_allowed_alphabet()
    {
        const string allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";

        Assert.All(Encoder.GenerateRandomPassword(64), ch => Assert.Contains(ch, allowed));
    }
}
