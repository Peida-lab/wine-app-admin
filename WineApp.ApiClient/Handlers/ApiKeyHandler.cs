namespace WineApp.ApiClient.Handlers;

public sealed class ApiKeyHandler : DelegatingHandler
{
    private const string HeaderName = "X-Api-Key";

    private readonly string _apiKey;
    private readonly Uri _baseAddress;

    public ApiKeyHandler(string apiKey, Uri baseAddress)
        : base(new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ArgumentNullException.ThrowIfNull(baseAddress);

        if (!baseAddress.IsAbsoluteUri ||
            baseAddress.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException(
                "API base address must use HTTPS.",
                nameof(baseAddress));
        }

        _apiKey = apiKey;
        _baseAddress = baseAddress;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var isWriteOperation =
            request.Method == HttpMethod.Post ||
            request.Method == HttpMethod.Put ||
            request.Method == HttpMethod.Delete ||
            request.Method == HttpMethod.Patch;

        if (isWriteOperation)
        {
            var requestUri = request.RequestUri;

            if (requestUri is null ||
                !requestUri.IsAbsoluteUri ||
                !_baseAddress.IsBaseOf(requestUri))
            {
                throw new InvalidOperationException(
                    "Cannot send API key to an untrusted address.");
            }

            request.Headers.Remove(HeaderName);
            request.Headers.Add(HeaderName, _apiKey);
        }

        return base.SendAsync(request, cancellationToken);
    }
}