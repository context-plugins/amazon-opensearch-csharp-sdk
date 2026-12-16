using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonOpensearch.Core;
using AmazonOpensearch.Core.Exceptions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Core.Request;
using AmazonOpensearch.Core.Response;
using AmazonOpensearch.Errors;
using AmazonOpensearch.Requests.TagsRemoval;

namespace AmazonOpensearch.Api;

public sealed class TagsRemoval
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TagsRemoval(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Remove Tags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveTagsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the specified set of tags from an Amazon OpenSearch Service domain, data source, or application. For more information, see Tagging Amazon OpenSearch Service resources.
    /// </remarks>
    public Task<string> RemoveTags(RemoveTagsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/tags-removal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            RemoveTagsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Tags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="RemoveTagsError"/> instance.</returns>
    /// <remarks>
    /// Removes the specified set of tags from an Amazon OpenSearch Service domain, data source, or application. For more information, see Tagging Amazon OpenSearch Service resources.
    /// </remarks>
    public Task<ApiResult<string, RemoveTagsError>> RemoveTagsAsResult(RemoveTagsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/tags-removal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            RemoveTagsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Tags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveTags1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the specified set of tags from the specified Elasticsearch domain.
    /// </remarks>
    public Task<string> RemoveTags1(RemoveTags1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/tags-removal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            RemoveTags1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Tags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="RemoveTags1Error"/> instance.</returns>
    /// <remarks>
    /// Removes the specified set of tags from the specified Elasticsearch domain.
    /// </remarks>
    public Task<ApiResult<string, RemoveTags1Error>> RemoveTags1AsResult(RemoveTags1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/tags-removal"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<string>(),
            RemoveTags1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
