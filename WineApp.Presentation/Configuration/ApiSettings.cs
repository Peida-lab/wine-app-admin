using System;

namespace WineApp.Presentation.Configuration;

public sealed class ApiSettings
{
    public required string BaseAddress { get; init; }

    public required int TimeoutSeconds { get; init; }

    public void Validate()
    {
        if (!Uri.TryCreate(
            BaseAddress,
            UriKind.Absolute,
            out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException(
                "API-adressen måste vara en giltig HTTPS-adress.");
        }

        if (!BaseAddress.EndsWith('/'))
        {
            throw new InvalidOperationException(
                "API-adressen måste avslutas med ett snedstreck.");
        }

        if (TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException(
                "Timeout måste vara större än 0 sekunder.");
        }
    }
}