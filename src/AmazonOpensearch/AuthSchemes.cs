using AmazonOpensearch.Core;
using AmazonOpensearch.Core.Authentication;
using AmazonOpensearch.Core.Authentication.ApiKey;

namespace AmazonOpensearch;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonOpensearchClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_OPENSEARCH_SIGV4"));
    }
}
