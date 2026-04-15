namespace Application.Abstractions.Webhooks;

/// <summary>
/// Validates webhook request signatures to ensure authenticity.
/// Each webhook provider (Stripe, GitHub, Shopify, etc.) uses a shared secret
/// and a signing algorithm to prove the request originated from them.
/// </summary>
public interface IWebhookSignatureValidator
{
    /// <summary>
    /// Validates the webhook payload against the provided signature.
    /// </summary>
    /// <param name="payload">The raw request body.</param>
    /// <param name="signatureHeader">The signature header value from the webhook request.</param>
    /// <param name="secret">The shared secret used to compute the expected signature.</param>
    /// <returns>True if the signature is valid; otherwise, false.</returns>
    bool Validate(string payload, string signatureHeader, string secret);
}
