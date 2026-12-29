using System.Security.Cryptography;
using System.Text;

namespace WineApp.Api.Security;

public sealed class ApiKeyValidator
{
    private readonly byte[] _expectedApiKey;

    public ApiKeyValidator(IConfiguration configuration)
    {
        var apiKey = configuration["ApiSecurity:WriteApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Write API key is not configured.");
        }

        _expectedApiKey = Encoding.UTF8.GetBytes(apiKey);
    }

    public bool IsValid(string? providedApiKey)
    {
        if (string.IsNullOrWhiteSpace(providedApiKey))
        {
            return false;
        }

        var providedKeyBytes =
            Encoding.UTF8.GetBytes(providedApiKey);

        return CryptographicOperations.FixedTimeEquals(
            _expectedApiKey,
            providedKeyBytes);
    }
}