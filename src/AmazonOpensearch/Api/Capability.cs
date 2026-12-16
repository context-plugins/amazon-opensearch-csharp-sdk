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
using AmazonOpensearch.Requests.Capability;

namespace AmazonOpensearch.Api;

public sealed class Capability
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Capability(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Deregister Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeregisterCapabilityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterCapabilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters a capability from an OpenSearch UI application. This operation removes the capability and its associated configuration.
    /// </remarks>
    public Task<DeregisterCapabilityResponse> DeregisterCapability(DeregisterCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/deregister/{capabilityName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("capabilityName", request.CapabilityName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterCapabilityResponse>(),
            DeregisterCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeregisterCapabilityResponse"/> of <see cref="DeregisterCapabilityError"/> instance.</returns>
    /// <remarks>
    /// Deregisters a capability from an OpenSearch UI application. This operation removes the capability and its associated configuration.
    /// </remarks>
    public Task<ApiResult<DeregisterCapabilityResponse, DeregisterCapabilityError>> DeregisterCapabilityAsResult(DeregisterCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/deregister/{capabilityName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("capabilityName", request.CapabilityName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterCapabilityResponse>(),
            DeregisterCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCapabilityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCapabilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a registered capability for an OpenSearch UI application, including its configuration and current status.
    /// </remarks>
    public Task<GetCapabilityResponse> GetCapability(GetCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/{capabilityName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("capabilityName", request.CapabilityName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCapabilityResponse>(),
            GetCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCapabilityResponse"/> of <see cref="GetCapabilityError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a registered capability for an OpenSearch UI application, including its configuration and current status.
    /// </remarks>
    public Task<ApiResult<GetCapabilityResponse, GetCapabilityError>> GetCapabilityAsResult(GetCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/{capabilityName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("capabilityName", request.CapabilityName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCapabilityResponse>(),
            GetCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterCapabilityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterCapabilityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Registers a capability for an OpenSearch UI application. Use this operation to enable specific capabilities, such as AI features, for a given application. The capability configuration defines the type and settings of the capability to register. For more information about the AI features, see Agentic AI for OpenSearch UI.
    /// </remarks>
    public Task<RegisterCapabilityResponse> RegisterCapability(RegisterCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/register"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCapabilityResponse>(),
            RegisterCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Capability
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterCapabilityResponse"/> of <see cref="RegisterCapabilityError"/> instance.</returns>
    /// <remarks>
    /// Registers a capability for an OpenSearch UI application. Use this operation to enable specific capabilities, such as AI features, for a given application. The capability configuration defines the type and settings of the capability to register. For more information about the AI features, see Agentic AI for OpenSearch UI.
    /// </remarks>
    public Task<ApiResult<RegisterCapabilityResponse, RegisterCapabilityError>> RegisterCapabilityAsResult(RegisterCapabilityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/application/{applicationId}/capability/register"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterCapabilityResponse>(),
            RegisterCapabilityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
