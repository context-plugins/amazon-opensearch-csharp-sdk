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
using AmazonOpensearch.Models;
using AmazonOpensearch.Requests.Replication;

namespace AmazonOpensearch.Api;

public sealed class Replication
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Replication(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Replication Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddReplicationPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddReplicationPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts replicating a domain to a peer domain in another AWS Region. A domain can have one peer. The domain you call becomes the primary and the peer becomes the secondary, which receives a copy of the primary's indexes and serves read requests. Replication is established asynchronously. Use the DescribeDomainReplication operation to check whether the relationship has reached the ACTIVE state.
    /// </remarks>
    public Task<AddReplicationPeerResponse> AddReplicationPeer(AddReplicationPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/addPeer"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddReplicationPeerResponse>(),
            AddReplicationPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Replication Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddReplicationPeerResponse"/> of <see cref="AddReplicationPeerError"/> instance.</returns>
    /// <remarks>
    /// Starts replicating a domain to a peer domain in another AWS Region. A domain can have one peer. The domain you call becomes the primary and the peer becomes the secondary, which receives a copy of the primary's indexes and serves read requests. Replication is established asynchronously. Use the DescribeDomainReplication operation to check whether the relationship has reached the ACTIVE state.
    /// </remarks>
    public Task<ApiResult<AddReplicationPeerResponse, AddReplicationPeerError>> AddReplicationPeerAsResult(AddReplicationPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/addPeer"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddReplicationPeerResponse>(),
            AddReplicationPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainReplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainReplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the replication arrangement that a domain participates in, including the domain's role and the state of its relationship with each peer. A domain that is not replicating is returned with an empty Peers list and no Role. Returns ResourceNotFoundException if the domain does not exist.
    /// </remarks>
    public Task<DescribeDomainReplicationResponse> DescribeDomainReplication(DescribeDomainReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainReplicationResponse>(),
            DescribeDomainReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainReplicationResponse"/> of <see cref="DescribeDomainReplicationError"/> instance.</returns>
    /// <remarks>
    /// Describes the replication arrangement that a domain participates in, including the domain's role and the state of its relationship with each peer. A domain that is not replicating is returned with an empty Peers list and no Role. Returns ResourceNotFoundException if the domain does not exist.
    /// </remarks>
    public Task<ApiResult<DescribeDomainReplicationResponse, DescribeDomainReplicationError>> DescribeDomainReplicationAsResult(DescribeDomainReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainReplicationResponse>(),
            DescribeDomainReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Failover Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FailoverReplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FailoverReplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Promotes a secondary domain to primary without coordinating with the current primary. Use this operation when the primary is unreachable and you cannot wait for it to recover. Writes that had not yet replicated when the primary became unreachable are lost. You must set AllowDataLoss to acknowledge this. To promote a domain without losing writes, use the SwitchoverReplication operation instead. Call this operation in the Region of the domain you want to promote.
    /// </remarks>
    public Task<FailoverReplicationResponse> FailoverReplication(FailoverReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/failover"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FailoverReplicationResponse>(),
            FailoverReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Failover Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FailoverReplicationResponse"/> of <see cref="FailoverReplicationError"/> instance.</returns>
    /// <remarks>
    /// Promotes a secondary domain to primary without coordinating with the current primary. Use this operation when the primary is unreachable and you cannot wait for it to recover. Writes that had not yet replicated when the primary became unreachable are lost. You must set AllowDataLoss to acknowledge this. To promote a domain without losing writes, use the SwitchoverReplication operation instead. Call this operation in the Region of the domain you want to promote.
    /// </remarks>
    public Task<ApiResult<FailoverReplicationResponse, FailoverReplicationError>> FailoverReplicationAsResult(FailoverReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/failover"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FailoverReplicationResponse>(),
            FailoverReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Replication Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RemoveReplicationPeerResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveReplicationPeerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops replicating a domain to its peer. Replication ends for both domains, and each domain keeps the data it holds at that point. Neither domain is deleted.
    /// </remarks>
    public Task<RemoveReplicationPeerResponse> RemoveReplicationPeer(RemoveReplicationPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/removePeer"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemoveReplicationPeerResponse>(),
            RemoveReplicationPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Replication Peer
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RemoveReplicationPeerResponse"/> of <see cref="RemoveReplicationPeerError"/> instance.</returns>
    /// <remarks>
    /// Stops replicating a domain to its peer. Replication ends for both domains, and each domain keeps the data it holds at that point. Neither domain is deleted.
    /// </remarks>
    public Task<ApiResult<RemoveReplicationPeerResponse, RemoveReplicationPeerError>> RemoveReplicationPeerAsResult(RemoveReplicationPeerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/removePeer"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RemoveReplicationPeerResponse>(),
            RemoveReplicationPeerError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Switchover Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SwitchoverReplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SwitchoverReplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Promotes a secondary domain to primary, coordinating with the current primary so that no writes are lost. Use this operation for planned role changes, such as testing your recovery procedure or moving write traffic to another Region. Call this operation in the Region of the domain you want to promote. If the current primary is unreachable, use the FailoverReplication operation instead.
    /// </remarks>
    public Task<SwitchoverReplicationResponse> SwitchoverReplication(SwitchoverReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/switchover"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SwitchoverReplicationResponse>(),
            SwitchoverReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Switchover Replication
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SwitchoverReplicationResponse"/> of <see cref="SwitchoverReplicationError"/> instance.</returns>
    /// <remarks>
    /// Promotes a secondary domain to primary, coordinating with the current primary so that no writes are lost. Use this operation for planned role changes, such as testing your recovery procedure or moving write traffic to another Region. Call this operation in the Region of the domain you want to promote. If the current primary is unreachable, use the FailoverReplication operation instead.
    /// </remarks>
    public Task<ApiResult<SwitchoverReplicationResponse, SwitchoverReplicationError>> SwitchoverReplicationAsResult(SwitchoverReplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/replication/switchover"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SwitchoverReplicationResponse>(),
            SwitchoverReplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
