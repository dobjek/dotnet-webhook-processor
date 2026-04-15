using System.Security.Cryptography;
using System.Text;
using Infrastructure.Webhooks;

namespace Application.Tests.Infrastructure;

[TestClass]
public class HmacSignatureValidatorTests
{
    private readonly HmacSignatureValidator _validator = new();

    private static string ComputeSignature(string payload, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexStringLower(hash);
    }

    [TestMethod]
    public void Validate_ValidSignature_ReturnsTrue()
    {
        // Arrange
        const string payload = """{"event":"order.completed"}""";
        const string secret = "whsec_test_secret_123";
        var signature = ComputeSignature(payload, secret);

        // Act
        var result = _validator.Validate(payload, signature, secret);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Validate_InvalidSignature_ReturnsFalse()
    {
        // Arrange
        const string payload = """{"event":"order.completed"}""";
        const string secret = "whsec_test_secret_123";
        const string wrongSignature = "deadbeefdeadbeefdeadbeefdeadbeefdeadbeefdeadbeefdeadbeefdeadbeef";

        // Act
        var result = _validator.Validate(payload, wrongSignature, secret);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Validate_TamperedPayload_ReturnsFalse()
    {
        // Arrange
        const string originalPayload = """{"event":"order.completed"}""";
        const string tamperedPayload = """{"event":"order.cancelled"}""";
        const string secret = "whsec_test_secret_123";
        var signature = ComputeSignature(originalPayload, secret);

        // Act
        var result = _validator.Validate(tamperedPayload, signature, secret);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Validate_Sha256PrefixedSignature_ReturnsTrue()
    {
        // Arrange
        const string payload = """{"ref":"refs/heads/main"}""";
        const string secret = "github_webhook_secret";
        var rawSignature = ComputeSignature(payload, secret);
        var prefixedSignature = $"sha256={rawSignature}";

        // Act
        var result = _validator.Validate(payload, prefixedSignature, secret);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Validate_EmptyPayload_ReturnsFalse()
    {
        // Act
        var result = _validator.Validate("", "some_signature", "some_secret");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Validate_EmptySignature_ReturnsFalse()
    {
        // Act
        var result = _validator.Validate("payload", "", "some_secret");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Validate_EmptySecret_ReturnsFalse()
    {
        // Act
        var result = _validator.Validate("payload", "some_signature", "");

        // Assert
        Assert.IsFalse(result);
    }
}
