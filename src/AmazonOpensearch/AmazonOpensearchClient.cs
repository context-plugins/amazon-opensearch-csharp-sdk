using System.Net.Http;
using AmazonOpensearch.Api;
using AmazonOpensearch.Core;
using AmazonOpensearch.Core.Configuration;
using AmazonOpensearch.Core.Logging;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon OpenSearch Service. 5 operation(s).
/// </summary>
public sealed class AmazonOpensearchClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonOpensearchClient(HttpClient httpClient, AmazonOpensearchClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonOpensearchClient/2021-01-01 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2021-01-01"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_OPENSEARCH_LOG"),
            "AmazonOpensearchClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AccessPolicy AccessPolicy => field ??= new AccessPolicy(_rawClient, _server, _auth);

    public Capability Capability => field ??= new Capability(_rawClient, _server, _auth);

    public Collection Collection => field ??= new Collection(_rawClient, _server, _auth);

    public CollectionGroup CollectionGroup => field ??= new CollectionGroup(_rawClient, _server, _auth);

    public Config Config => field ??= new Config(_rawClient, _server, _auth);

    public DataSourceApi DataSourceApi => field ??= new DataSourceApi(_rawClient, _server, _auth);

    public Domain Domain => field ??= new Domain(_rawClient, _server, _auth);

    public Es Es => field ??= new Es(_rawClient, _server, _auth);

    public IndexApi IndexApi => field ??= new IndexApi(_rawClient, _server, _auth);

    public IngestionJob IngestionJob => field ??= new IngestionJob(_rawClient, _server, _auth);

    public IngestionStream IngestionStream => field ??= new IngestionStream(_rawClient, _server, _auth);

    public LifecyclePolicy LifecyclePolicy => field ??= new LifecyclePolicy(_rawClient, _server, _auth);

    public OpenSearch OpenSearch => field ??= new OpenSearch(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Osis Osis => field ??= new Osis(_rawClient, _server, _auth);

    public Packages Packages => field ??= new Packages(_rawClient, _server, _auth);

    public Replication Replication => field ??= new Replication(_rawClient, _server, _auth);

    public SecurityConfig SecurityConfig => field ??= new SecurityConfig(_rawClient, _server, _auth);

    public SecurityPolicy SecurityPolicy => field ??= new SecurityPolicy(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public TagsRemoval TagsRemoval => field ??= new TagsRemoval(_rawClient, _server, _auth);
}
