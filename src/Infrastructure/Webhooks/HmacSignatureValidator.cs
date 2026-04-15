using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Webhooks;

namespace Infrastructure.Webhooks;

/// <summary>
/// Validates webhook signatures using HMAC-SHA256.
///
/// Most webhook providers (Stripe, GitHub, Shopify, etc.) sign payloads with
/// HMAC-SHA256 using a shared secret. The signature is sent in a request header
/// (e.g., X-Hub-Signature-256, Stripe-Signature).
///
/// This implementation uses constant-time comparison to prevent timing attacks.
/// </summary>
public sealed class HmacSignatureValidator : IWebhookSignatureValidator
{
    /// <summary>
    /// Validates the HMAC-SHA256 signature of a webhook payload.
    /// </summary>
    /// <param name="payload">The raw request body.</param>
    /// <param name="signatureHeader">
    /// The signature header value. Supports both raw hex and "sha256=" prefixed formats.
    /// </param>
    /// <param name="secret">The shared secret for this webhook provider.</param>
    /// <returns>True if the signature is valid.</returns>
    public bool Validate(string payload, string signatureHeader, string secret)
    {
        if (string.IsNullOrEmpty(payload) || string.IsNullOrEmpty(signatureHeader) || string.IsNullOrEmpty(secret))
            return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var expected = Convert.ToHexStringLower(hash);

        // Strip common prefixes (GitHub uses "sha256=", others may differ)
        var actual = signatureHeader
            .Replace("sha256=", "", StringComparison.OrdinalIgnoreCase)
            .ToLowerInvariant()
            .Trim();

        // Constant-time comparison to prevent timing attacks
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(actual));
    }
}
