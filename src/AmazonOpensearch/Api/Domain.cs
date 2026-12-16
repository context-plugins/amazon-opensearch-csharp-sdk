using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonOpensearch.Core;
using AmazonOpensearch.Core.Exceptions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Core.Request;
using AmazonOpensearch.Core.Response;
using AmazonOpensearch.Errors;
using AmazonOpensearch.Models;
using AmazonOpensearch.Requests.Domain;

namespace AmazonOpensearch.Api;

public sealed class Domain
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Domain(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Domain Names
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainNamesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainNamesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the names of all Amazon OpenSearch Service domains owned by the current user in the active Region.
    /// </remarks>
    public Task<ListDomainNamesResponse> ListDomainNames(ListDomainNamesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/domain"),
            [],
            [new Param("engineType", request.EngineType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainNamesResponse>(),
            ListDomainNamesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Names
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainNamesResponse"/> of <see cref="ListDomainNamesError"/> instance.</returns>
    /// <remarks>
    /// Returns the names of all Amazon OpenSearch Service domains owned by the current user in the active Region.
    /// </remarks>
    public Task<ApiResult<ListDomainNamesResponse, ListDomainNamesError>> ListDomainNamesAsResult(ListDomainNamesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/domain"),
            [],
            [new Param("engineType", request.EngineType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainNamesResponse>(),
            ListDomainNamesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Names
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListDomainNamesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainNames1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the name of all Elasticsearch domains owned by the current user's account.
    /// </remarks>
    public Task<EsListDomainNamesResponse> ListDomainNames1(ListDomainNames1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/domain"),
            [],
            [new Param("engineType", request.EngineType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListDomainNamesResponse>(),
            ListDomainNames1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domain Names
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListDomainNamesResponse"/> of <see cref="ListDomainNames1Error"/> instance.</returns>
    /// <remarks>
    /// Returns the name of all Elasticsearch domains owned by the current user's account.
    /// </remarks>
    public Task<ApiResult<EsListDomainNamesResponse, ListDomainNames1Error>> ListDomainNames1AsResult(ListDomainNames1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/domain"),
            [],
            [new Param("engineType", request.EngineType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListDomainNamesResponse>(),
            ListDomainNames1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDomainsForPackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainsForPackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ListDomainsForPackageResponse> ListDomainsForPackage(ListDomainsForPackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}/domains"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainsForPackageResponse>(),
            ListDomainsForPackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainsForPackageResponse"/> of <see cref="ListDomainsForPackageError"/> instance.</returns>
    /// <remarks>
    /// Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<ListDomainsForPackageResponse, ListDomainsForPackageError>> ListDomainsForPackageAsResult(ListDomainsForPackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}/domains"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDomainsForPackageResponse>(),
            ListDomainsForPackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListDomainsForPackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainsForPackage1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon ES domains associated with the package.
    /// </remarks>
    public Task<EsListDomainsForPackageResponse> ListDomainsForPackage1(ListDomainsForPackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}/domains"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListDomainsForPackageResponse>(),
            ListDomainsForPackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListDomainsForPackageResponse"/> of <see cref="ListDomainsForPackage1Error"/> instance.</returns>
    /// <remarks>
    /// Lists all Amazon ES domains associated with the package.
    /// </remarks>
    public Task<ApiResult<EsListDomainsForPackageResponse, ListDomainsForPackage1Error>> ListDomainsForPackage1AsResult(ListDomainsForPackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}/domains"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListDomainsForPackageResponse>(),
            ListDomainsForPackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPackagesForDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPackagesForDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ListPackagesForDomainResponse> ListPackagesForDomain(ListPackagesForDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/domain/{DomainName}/packages"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPackagesForDomainResponse>(),
            ListPackagesForDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPackagesForDomainResponse"/> of <see cref="ListPackagesForDomainError"/> instance.</returns>
    /// <remarks>
    /// Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<ListPackagesForDomainResponse, ListPackagesForDomainError>> ListPackagesForDomainAsResult(ListPackagesForDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/domain/{DomainName}/packages"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPackagesForDomainResponse>(),
            ListPackagesForDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListPackagesForDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPackagesForDomain1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all packages associated with the Amazon ES domain.
    /// </remarks>
    public Task<EsListPackagesForDomainResponse> ListPackagesForDomain1(ListPackagesForDomain1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/domain/{DomainName}/packages"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListPackagesForDomainResponse>(),
            ListPackagesForDomain1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListPackagesForDomainResponse"/> of <see cref="ListPackagesForDomain1Error"/> instance.</returns>
    /// <remarks>
    /// Lists all packages associated with the Amazon ES domain.
    /// </remarks>
    public Task<ApiResult<EsListPackagesForDomainResponse, ListPackagesForDomain1Error>> ListPackagesForDomain1AsResult(ListPackagesForDomain1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/domain/{DomainName}/packages"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListPackagesForDomainResponse>(),
            ListPackagesForDomain1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
