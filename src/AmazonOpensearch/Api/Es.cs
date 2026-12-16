using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonOpensearch.Core;
using AmazonOpensearch.Core.Exceptions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Core.Request;
using AmazonOpensearch.Core.Response;
using AmazonOpensearch.Errors;
using AmazonOpensearch.Models;
using AmazonOpensearch.Requests.Es;

namespace AmazonOpensearch.Api;

public sealed class Es
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Es(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Accept Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptInboundCrossClusterSearchConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptInboundCrossClusterSearchConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the destination domain owner to accept an inbound cross-cluster search connection request.
    /// </remarks>
    public Task<AcceptInboundCrossClusterSearchConnectionResponse> AcceptInboundCrossClusterSearchConnection(AcceptInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}/accept"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptInboundCrossClusterSearchConnectionResponse>(),
            AcceptInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Accept Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AcceptInboundCrossClusterSearchConnectionResponse"/> of <see cref="AcceptInboundCrossClusterSearchConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the destination domain owner to accept an inbound cross-cluster search connection request.
    /// </remarks>
    public Task<ApiResult<AcceptInboundCrossClusterSearchConnectionResponse, AcceptInboundCrossClusterSearchConnectionError>> AcceptInboundCrossClusterSearchConnectionAsResult(AcceptInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}/accept"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptInboundCrossClusterSearchConnectionResponse>(),
            AcceptInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Authorize Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorizeVpcEndpointAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthorizeVpcEndpointAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<AuthorizeVpcEndpointAccessResponse> AuthorizeVpcEndpointAccess(AuthorizeVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/authorizeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorizeVpcEndpointAccessResponse>(),
            AuthorizeVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Authorize Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AuthorizeVpcEndpointAccessResponse"/> of <see cref="AuthorizeVpcEndpointAccessError"/> instance.</returns>
    /// <remarks>
    /// Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<AuthorizeVpcEndpointAccessResponse, AuthorizeVpcEndpointAccessError>> AuthorizeVpcEndpointAccessAsResult(AuthorizeVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/authorizeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorizeVpcEndpointAccessResponse>(),
            AuthorizeVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Authorize Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorizeVpcEndpointAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AuthorizeVpcEndpointAccess1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<AuthorizeVpcEndpointAccessResponse> AuthorizeVpcEndpointAccess1(AuthorizeVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/authorizeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorizeVpcEndpointAccessResponse>(),
            AuthorizeVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Authorize Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AuthorizeVpcEndpointAccessResponse"/> of <see cref="AuthorizeVpcEndpointAccess1Error"/> instance.</returns>
    /// <remarks>
    /// Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<AuthorizeVpcEndpointAccessResponse, AuthorizeVpcEndpointAccess1Error>> AuthorizeVpcEndpointAccess1AsResult(AuthorizeVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/authorizeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AuthorizeVpcEndpointAccessResponse>(),
            AuthorizeVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Elasticsearch Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelElasticsearchServiceSoftwareUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelElasticsearchServiceSoftwareUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a scheduled service software update for an Amazon ES domain. You can only perform this operation before the AutomatedUpdateDate and when the UpdateStatus is in the PENDING_UPDATE state.
    /// </remarks>
    public Task<CancelElasticsearchServiceSoftwareUpdateResponse> CancelElasticsearchServiceSoftwareUpdate(CancelElasticsearchServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/serviceSoftwareUpdate/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelElasticsearchServiceSoftwareUpdateResponse>(),
            CancelElasticsearchServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Elasticsearch Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelElasticsearchServiceSoftwareUpdateResponse"/> of <see cref="CancelElasticsearchServiceSoftwareUpdateError"/> instance.</returns>
    /// <remarks>
    /// Cancels a scheduled service software update for an Amazon ES domain. You can only perform this operation before the AutomatedUpdateDate and when the UpdateStatus is in the PENDING_UPDATE state.
    /// </remarks>
    public Task<ApiResult<CancelElasticsearchServiceSoftwareUpdateResponse, CancelElasticsearchServiceSoftwareUpdateError>> CancelElasticsearchServiceSoftwareUpdateAsResult(CancelElasticsearchServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/serviceSoftwareUpdate/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelElasticsearchServiceSoftwareUpdateResponse>(),
            CancelElasticsearchServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateElasticsearchDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateElasticsearchDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new Elasticsearch domain. For more information, see Creating Elasticsearch Domains in the Amazon Elasticsearch Service Developer Guide.
    /// </remarks>
    public Task<CreateElasticsearchDomainResponse> CreateElasticsearchDomain(CreateElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateElasticsearchDomainResponse>(),
            CreateElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateElasticsearchDomainResponse"/> of <see cref="CreateElasticsearchDomainError"/> instance.</returns>
    /// <remarks>
    /// Creates a new Elasticsearch domain. For more information, see Creating Elasticsearch Domains in the Amazon Elasticsearch Service Developer Guide.
    /// </remarks>
    public Task<ApiResult<CreateElasticsearchDomainResponse, CreateElasticsearchDomainError>> CreateElasticsearchDomainAsResult(CreateElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateElasticsearchDomainResponse>(),
            CreateElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Outbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOutboundCrossClusterSearchConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOutboundCrossClusterSearchConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new cross-cluster search connection from a source domain to a destination domain.
    /// </remarks>
    public Task<CreateOutboundCrossClusterSearchConnectionResponse> CreateOutboundCrossClusterSearchConnection(CreateOutboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/outboundConnection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOutboundCrossClusterSearchConnectionResponse>(),
            CreateOutboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Outbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateOutboundCrossClusterSearchConnectionResponse"/> of <see cref="CreateOutboundCrossClusterSearchConnectionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new cross-cluster search connection from a source domain to a destination domain.
    /// </remarks>
    public Task<ApiResult<CreateOutboundCrossClusterSearchConnectionResponse, CreateOutboundCrossClusterSearchConnectionError>> CreateOutboundCrossClusterSearchConnectionAsResult(CreateOutboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/outboundConnection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOutboundCrossClusterSearchConnectionResponse>(),
            CreateOutboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateVpcEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVpcEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service-managed VPC endpoint.
    /// </remarks>
    public Task<CreateVpcEndpointResponse> CreateVpcEndpoint(CreateVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcEndpointResponse>(),
            CreateVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateVpcEndpointResponse"/> of <see cref="CreateVpcEndpointError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service-managed VPC endpoint.
    /// </remarks>
    public Task<ApiResult<CreateVpcEndpointResponse, CreateVpcEndpointError>> CreateVpcEndpointAsResult(CreateVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcEndpointResponse>(),
            CreateVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteElasticsearchDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteElasticsearchDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently deletes the specified Elasticsearch domain and all of its data. Once a domain is deleted, it cannot be recovered.
    /// </remarks>
    public Task<DeleteElasticsearchDomainResponse> DeleteElasticsearchDomain(DeleteElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteElasticsearchDomainResponse>(),
            DeleteElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteElasticsearchDomainResponse"/> of <see cref="DeleteElasticsearchDomainError"/> instance.</returns>
    /// <remarks>
    /// Permanently deletes the specified Elasticsearch domain and all of its data. Once a domain is deleted, it cannot be recovered.
    /// </remarks>
    public Task<ApiResult<DeleteElasticsearchDomainResponse, DeleteElasticsearchDomainError>> DeleteElasticsearchDomainAsResult(DeleteElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteElasticsearchDomainResponse>(),
            DeleteElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Elasticsearch Service Role
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteElasticsearchServiceRoleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the service-linked role that Elasticsearch Service uses to manage and maintain VPC domains. Role deletion will fail if any existing VPC domains use the role. You must delete any such Elasticsearch domains before deleting the role. See Deleting Elasticsearch Service Role in VPC Endpoints for Amazon Elasticsearch Service Domains.
    /// </remarks>
    public Task<string> DeleteElasticsearchServiceRole(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/role"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteElasticsearchServiceRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Elasticsearch Service Role
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteElasticsearchServiceRoleError"/> instance.</returns>
    /// <remarks>
    /// Deletes the service-linked role that Elasticsearch Service uses to manage and maintain VPC domains. Role deletion will fail if any existing VPC domains use the role. You must delete any such Elasticsearch domains before deleting the role. See Deleting Elasticsearch Service Role in VPC Endpoints for Amazon Elasticsearch Service Domains.
    /// </remarks>
    public Task<ApiResult<string, DeleteElasticsearchServiceRoleError>> DeleteElasticsearchServiceRoleAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/role"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteElasticsearchServiceRoleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteInboundCrossClusterSearchConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInboundCrossClusterSearchConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the destination domain owner to delete an existing inbound cross-cluster search connection.
    /// </remarks>
    public Task<DeleteInboundCrossClusterSearchConnectionResponse> DeleteInboundCrossClusterSearchConnection(DeleteInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteInboundCrossClusterSearchConnectionResponse>(),
            DeleteInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteInboundCrossClusterSearchConnectionResponse"/> of <see cref="DeleteInboundCrossClusterSearchConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the destination domain owner to delete an existing inbound cross-cluster search connection.
    /// </remarks>
    public Task<ApiResult<DeleteInboundCrossClusterSearchConnectionResponse, DeleteInboundCrossClusterSearchConnectionError>> DeleteInboundCrossClusterSearchConnectionAsResult(DeleteInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteInboundCrossClusterSearchConnectionResponse>(),
            DeleteInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Outbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteOutboundCrossClusterSearchConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOutboundCrossClusterSearchConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the source domain owner to delete an existing outbound cross-cluster search connection.
    /// </remarks>
    public Task<DeleteOutboundCrossClusterSearchConnectionResponse> DeleteOutboundCrossClusterSearchConnection(DeleteOutboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/outboundConnection/{CrossClusterSearchConnectionId}"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteOutboundCrossClusterSearchConnectionResponse>(),
            DeleteOutboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Outbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteOutboundCrossClusterSearchConnectionResponse"/> of <see cref="DeleteOutboundCrossClusterSearchConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the source domain owner to delete an existing outbound cross-cluster search connection.
    /// </remarks>
    public Task<ApiResult<DeleteOutboundCrossClusterSearchConnectionResponse, DeleteOutboundCrossClusterSearchConnectionError>> DeleteOutboundCrossClusterSearchConnectionAsResult(DeleteOutboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/outboundConnection/{CrossClusterSearchConnectionId}"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteOutboundCrossClusterSearchConnectionResponse>(),
            DeleteOutboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteVpcEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVpcEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<DeleteVpcEndpointResponse> DeleteVpcEndpoint(DeleteVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/{VpcEndpointId}"),
            [new TemplateParam("VpcEndpointId", request.VpcEndpointId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcEndpointResponse>(),
            DeleteVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteVpcEndpointResponse"/> of <see cref="DeleteVpcEndpointError"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<DeleteVpcEndpointResponse, DeleteVpcEndpointError>> DeleteVpcEndpointAsResult(DeleteVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/{VpcEndpointId}"),
            [new TemplateParam("VpcEndpointId", request.VpcEndpointId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcEndpointResponse>(),
            DeleteVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Auto Tunes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainAutoTunesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainAutoTunesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of optimizations that Auto-Tune has made to an Amazon OpenSearch Service domain. For more information, see Auto-Tune for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeDomainAutoTunesResponse> DescribeDomainAutoTunes(DescribeDomainAutoTunesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/autoTunes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainAutoTunesResponse>(),
            DescribeDomainAutoTunesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Auto Tunes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainAutoTunesResponse"/> of <see cref="DescribeDomainAutoTunesError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of optimizations that Auto-Tune has made to an Amazon OpenSearch Service domain. For more information, see Auto-Tune for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeDomainAutoTunesResponse, DescribeDomainAutoTunesError>> DescribeDomainAutoTunesAsResult(DescribeDomainAutoTunesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/autoTunes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainAutoTunesResponse>(),
            DescribeDomainAutoTunesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Auto Tunes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsDescribeDomainAutoTunesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainAutoTunes1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides scheduled Auto-Tune action details for the Elasticsearch domain, such as Auto-Tune action type, description, severity, and scheduled date.
    /// </remarks>
    public Task<EsDescribeDomainAutoTunesResponse> DescribeDomainAutoTunes1(DescribeDomainAutoTunes1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/autoTunes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsDescribeDomainAutoTunesResponse>(),
            DescribeDomainAutoTunes1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Auto Tunes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsDescribeDomainAutoTunesResponse"/> of <see cref="DescribeDomainAutoTunes1Error"/> instance.</returns>
    /// <remarks>
    /// Provides scheduled Auto-Tune action details for the Elasticsearch domain, such as Auto-Tune action type, description, severity, and scheduled date.
    /// </remarks>
    public Task<ApiResult<EsDescribeDomainAutoTunesResponse, DescribeDomainAutoTunes1Error>> DescribeDomainAutoTunes1AsResult(DescribeDomainAutoTunes1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/autoTunes"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsDescribeDomainAutoTunesResponse>(),
            DescribeDomainAutoTunes1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Change Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainChangeProgressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainChangeProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the current blue/green deployment happening on an Amazon OpenSearch Service domain. For more information, see Making configuration changes in Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeDomainChangeProgressResponse> DescribeDomainChangeProgress(DescribeDomainChangeProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/progress"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("changeid", request.Changeid)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainChangeProgressResponse>(),
            DescribeDomainChangeProgressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Change Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainChangeProgressResponse"/> of <see cref="DescribeDomainChangeProgressError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the current blue/green deployment happening on an Amazon OpenSearch Service domain. For more information, see Making configuration changes in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeDomainChangeProgressResponse, DescribeDomainChangeProgressError>> DescribeDomainChangeProgressAsResult(DescribeDomainChangeProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/progress"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("changeid", request.Changeid)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainChangeProgressResponse>(),
            DescribeDomainChangeProgressError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Change Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainChangeProgressResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainChangeProgress1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the current blue/green deployment happening on a domain, including a change ID, status, and progress stages.
    /// </remarks>
    public Task<DescribeDomainChangeProgressResponse> DescribeDomainChangeProgress1(DescribeDomainChangeProgress1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/progress"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("changeid", request.Changeid)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainChangeProgressResponse>(),
            DescribeDomainChangeProgress1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Change Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainChangeProgressResponse"/> of <see cref="DescribeDomainChangeProgress1Error"/> instance.</returns>
    /// <remarks>
    /// Returns information about the current blue/green deployment happening on a domain, including a change ID, status, and progress stages.
    /// </remarks>
    public Task<ApiResult<DescribeDomainChangeProgressResponse, DescribeDomainChangeProgress1Error>> DescribeDomainChangeProgress1AsResult(DescribeDomainChangeProgress1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/progress"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("changeid", request.Changeid)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainChangeProgressResponse>(),
            DescribeDomainChangeProgress1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeElasticsearchDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeElasticsearchDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns domain configuration information about the specified Elasticsearch domain, including the domain ID, domain endpoint, and domain ARN.
    /// </remarks>
    public Task<DescribeElasticsearchDomainResponse> DescribeElasticsearchDomain(DescribeElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchDomainResponse>(),
            DescribeElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeElasticsearchDomainResponse"/> of <see cref="DescribeElasticsearchDomainError"/> instance.</returns>
    /// <remarks>
    /// Returns domain configuration information about the specified Elasticsearch domain, including the domain ID, domain endpoint, and domain ARN.
    /// </remarks>
    public Task<ApiResult<DescribeElasticsearchDomainResponse, DescribeElasticsearchDomainError>> DescribeElasticsearchDomainAsResult(DescribeElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchDomainResponse>(),
            DescribeElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeElasticsearchDomainConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeElasticsearchDomainConfig2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.
    /// </remarks>
    public Task<DescribeElasticsearchDomainConfigResponse> DescribeElasticsearchDomainConfig2(DescribeElasticsearchDomainConfig2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchDomainConfigResponse>(),
            DescribeElasticsearchDomainConfig2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeElasticsearchDomainConfigResponse"/> of <see cref="DescribeElasticsearchDomainConfig2Error"/> instance.</returns>
    /// <remarks>
    /// Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.
    /// </remarks>
    public Task<ApiResult<DescribeElasticsearchDomainConfigResponse, DescribeElasticsearchDomainConfig2Error>> DescribeElasticsearchDomainConfig2AsResult(DescribeElasticsearchDomainConfig2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchDomainConfigResponse>(),
            DescribeElasticsearchDomainConfig2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeElasticsearchDomainsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeElasticsearchDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns domain configuration information about the specified Elasticsearch domains, including the domain ID, domain endpoint, and domain ARN.
    /// </remarks>
    public Task<DescribeElasticsearchDomainsResponse> DescribeElasticsearchDomains(DescribeElasticsearchDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain-info"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeElasticsearchDomainsResponse>(),
            DescribeElasticsearchDomainsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeElasticsearchDomainsResponse"/> of <see cref="DescribeElasticsearchDomainsError"/> instance.</returns>
    /// <remarks>
    /// Returns domain configuration information about the specified Elasticsearch domains, including the domain ID, domain endpoint, and domain ARN.
    /// </remarks>
    public Task<ApiResult<DescribeElasticsearchDomainsResponse, DescribeElasticsearchDomainsError>> DescribeElasticsearchDomainsAsResult(DescribeElasticsearchDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain-info"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeElasticsearchDomainsResponse>(),
            DescribeElasticsearchDomainsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Instance Type Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeElasticsearchInstanceTypeLimitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeElasticsearchInstanceTypeLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describe Elasticsearch Limits for a given InstanceType and ElasticsearchVersion. When modifying existing Domain, specify the DomainName to know what Limits are supported for modifying.
    /// </remarks>
    public Task<DescribeElasticsearchInstanceTypeLimitsResponse> DescribeElasticsearchInstanceTypeLimits(DescribeElasticsearchInstanceTypeLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/instanceTypeLimits/{ElasticsearchVersion}/{InstanceType}"),
            [
                new TemplateParam("InstanceType", request.InstanceType),
                new TemplateParam("ElasticsearchVersion", request.ElasticsearchVersion),
            ],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchInstanceTypeLimitsResponse>(),
            DescribeElasticsearchInstanceTypeLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Instance Type Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeElasticsearchInstanceTypeLimitsResponse"/> of <see cref="DescribeElasticsearchInstanceTypeLimitsError"/> instance.</returns>
    /// <remarks>
    /// Describe Elasticsearch Limits for a given InstanceType and ElasticsearchVersion. When modifying existing Domain, specify the DomainName to know what Limits are supported for modifying.
    /// </remarks>
    public Task<ApiResult<DescribeElasticsearchInstanceTypeLimitsResponse, DescribeElasticsearchInstanceTypeLimitsError>> DescribeElasticsearchInstanceTypeLimitsAsResult(DescribeElasticsearchInstanceTypeLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/instanceTypeLimits/{ElasticsearchVersion}/{InstanceType}"),
            [
                new TemplateParam("InstanceType", request.InstanceType),
                new TemplateParam("ElasticsearchVersion", request.ElasticsearchVersion),
            ],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeElasticsearchInstanceTypeLimitsResponse>(),
            DescribeElasticsearchInstanceTypeLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Inbound Cross Cluster Search Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInboundCrossClusterSearchConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInboundCrossClusterSearchConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the inbound cross-cluster search connections for a destination domain.
    /// </remarks>
    public Task<DescribeInboundCrossClusterSearchConnectionsResponse> DescribeInboundCrossClusterSearchConnections(DescribeInboundCrossClusterSearchConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/inboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInboundCrossClusterSearchConnectionsResponse>(),
            DescribeInboundCrossClusterSearchConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Inbound Cross Cluster Search Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInboundCrossClusterSearchConnectionsResponse"/> of <see cref="DescribeInboundCrossClusterSearchConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the inbound cross-cluster search connections for a destination domain.
    /// </remarks>
    public Task<ApiResult<DescribeInboundCrossClusterSearchConnectionsResponse, DescribeInboundCrossClusterSearchConnectionsError>> DescribeInboundCrossClusterSearchConnectionsAsResult(DescribeInboundCrossClusterSearchConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/inboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInboundCrossClusterSearchConnectionsResponse>(),
            DescribeInboundCrossClusterSearchConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Outbound Cross Cluster Search Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeOutboundCrossClusterSearchConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeOutboundCrossClusterSearchConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the outbound cross-cluster search connections for a source domain.
    /// </remarks>
    public Task<DescribeOutboundCrossClusterSearchConnectionsResponse> DescribeOutboundCrossClusterSearchConnections(DescribeOutboundCrossClusterSearchConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/outboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeOutboundCrossClusterSearchConnectionsResponse>(),
            DescribeOutboundCrossClusterSearchConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Outbound Cross Cluster Search Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeOutboundCrossClusterSearchConnectionsResponse"/> of <see cref="DescribeOutboundCrossClusterSearchConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the outbound cross-cluster search connections for a source domain.
    /// </remarks>
    public Task<ApiResult<DescribeOutboundCrossClusterSearchConnectionsResponse, DescribeOutboundCrossClusterSearchConnectionsError>> DescribeOutboundCrossClusterSearchConnectionsAsResult(DescribeOutboundCrossClusterSearchConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/ccs/outboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeOutboundCrossClusterSearchConnectionsResponse>(),
            DescribeOutboundCrossClusterSearchConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Elasticsearch Instance Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReservedElasticsearchInstanceOfferingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReservedElasticsearchInstanceOfferingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists available reserved Elasticsearch instance offerings.
    /// </remarks>
    public Task<DescribeReservedElasticsearchInstanceOfferingsResponse> DescribeReservedElasticsearchInstanceOfferings(DescribeReservedElasticsearchInstanceOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/reservedInstanceOfferings"),
            [],
            [
                new Param("offeringId", request.OfferingId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedElasticsearchInstanceOfferingsResponse>(),
            DescribeReservedElasticsearchInstanceOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Elasticsearch Instance Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeReservedElasticsearchInstanceOfferingsResponse"/> of <see cref="DescribeReservedElasticsearchInstanceOfferingsError"/> instance.</returns>
    /// <remarks>
    /// Lists available reserved Elasticsearch instance offerings.
    /// </remarks>
    public Task<ApiResult<DescribeReservedElasticsearchInstanceOfferingsResponse, DescribeReservedElasticsearchInstanceOfferingsError>> DescribeReservedElasticsearchInstanceOfferingsAsResult(DescribeReservedElasticsearchInstanceOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/reservedInstanceOfferings"),
            [],
            [
                new Param("offeringId", request.OfferingId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedElasticsearchInstanceOfferingsResponse>(),
            DescribeReservedElasticsearchInstanceOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Elasticsearch Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReservedElasticsearchInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReservedElasticsearchInstancesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about reserved Elasticsearch instances for this account.
    /// </remarks>
    public Task<DescribeReservedElasticsearchInstancesResponse> DescribeReservedElasticsearchInstances(DescribeReservedElasticsearchInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/reservedInstances"),
            [],
            [
                new Param("reservationId", request.ReservationId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedElasticsearchInstancesResponse>(),
            DescribeReservedElasticsearchInstancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Elasticsearch Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeReservedElasticsearchInstancesResponse"/> of <see cref="DescribeReservedElasticsearchInstancesError"/> instance.</returns>
    /// <remarks>
    /// Returns information about reserved Elasticsearch instances for this account.
    /// </remarks>
    public Task<ApiResult<DescribeReservedElasticsearchInstancesResponse, DescribeReservedElasticsearchInstancesError>> DescribeReservedElasticsearchInstancesAsResult(DescribeReservedElasticsearchInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/reservedInstances"),
            [],
            [
                new Param("reservationId", request.ReservationId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedElasticsearchInstancesResponse>(),
            DescribeReservedElasticsearchInstancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeVpcEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeVpcEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes one or more Amazon OpenSearch Service-managed VPC endpoints.
    /// </remarks>
    public Task<DescribeVpcEndpointsResponse> DescribeVpcEndpoints(DescribeVpcEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeVpcEndpointsResponse>(),
            DescribeVpcEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeVpcEndpointsResponse"/> of <see cref="DescribeVpcEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Describes one or more Amazon OpenSearch Service-managed VPC endpoints.
    /// </remarks>
    public Task<ApiResult<DescribeVpcEndpointsResponse, DescribeVpcEndpointsError>> DescribeVpcEndpointsAsResult(DescribeVpcEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeVpcEndpointsResponse>(),
            DescribeVpcEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Compatible Elasticsearch Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCompatibleElasticsearchVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCompatibleElasticsearchVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of upgrade compatible Elastisearch versions. You can optionally pass a DomainName to get all upgrade compatible Elasticsearch versions for that specific domain.
    /// </remarks>
    public Task<GetCompatibleElasticsearchVersionsResponse> GetCompatibleElasticsearchVersions(GetCompatibleElasticsearchVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/compatibleVersions"),
            [],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleElasticsearchVersionsResponse>(),
            GetCompatibleElasticsearchVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Compatible Elasticsearch Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCompatibleElasticsearchVersionsResponse"/> of <see cref="GetCompatibleElasticsearchVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of upgrade compatible Elastisearch versions. You can optionally pass a DomainName to get all upgrade compatible Elasticsearch versions for that specific domain.
    /// </remarks>
    public Task<ApiResult<GetCompatibleElasticsearchVersionsResponse, GetCompatibleElasticsearchVersionsError>> GetCompatibleElasticsearchVersionsAsResult(GetCompatibleElasticsearchVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/compatibleVersions"),
            [],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleElasticsearchVersionsResponse>(),
            GetCompatibleElasticsearchVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUpgradeHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUpgradeHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the complete history of the last 10 upgrades performed on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<GetUpgradeHistoryResponse> GetUpgradeHistory(GetUpgradeHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/upgradeDomain/{DomainName}/history"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUpgradeHistoryResponse>(),
            GetUpgradeHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetUpgradeHistoryResponse"/> of <see cref="GetUpgradeHistoryError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the complete history of the last 10 upgrades performed on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<GetUpgradeHistoryResponse, GetUpgradeHistoryError>> GetUpgradeHistoryAsResult(GetUpgradeHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/upgradeDomain/{DomainName}/history"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUpgradeHistoryResponse>(),
            GetUpgradeHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsGetUpgradeHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUpgradeHistory1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the complete history of the last 10 upgrades that were performed on the domain.
    /// </remarks>
    public Task<EsGetUpgradeHistoryResponse> GetUpgradeHistory1(GetUpgradeHistory1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain/{DomainName}/history"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetUpgradeHistoryResponse>(),
            GetUpgradeHistory1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsGetUpgradeHistoryResponse"/> of <see cref="GetUpgradeHistory1Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves the complete history of the last 10 upgrades that were performed on the domain.
    /// </remarks>
    public Task<ApiResult<EsGetUpgradeHistoryResponse, GetUpgradeHistory1Error>> GetUpgradeHistory1AsResult(GetUpgradeHistory1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain/{DomainName}/history"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetUpgradeHistoryResponse>(),
            GetUpgradeHistory1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUpgradeStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUpgradeStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the most recent status of the last upgrade or upgrade eligibility check performed on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<GetUpgradeStatusResponse> GetUpgradeStatus(GetUpgradeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/upgradeDomain/{DomainName}/status"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUpgradeStatusResponse>(),
            GetUpgradeStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetUpgradeStatusResponse"/> of <see cref="GetUpgradeStatusError"/> instance.</returns>
    /// <remarks>
    /// Returns the most recent status of the last upgrade or upgrade eligibility check performed on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<GetUpgradeStatusResponse, GetUpgradeStatusError>> GetUpgradeStatusAsResult(GetUpgradeStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/upgradeDomain/{DomainName}/status"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUpgradeStatusResponse>(),
            GetUpgradeStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsGetUpgradeStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUpgradeStatus1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the latest status of the last upgrade or upgrade eligibility check that was performed on the domain.
    /// </remarks>
    public Task<EsGetUpgradeStatusResponse> GetUpgradeStatus1(GetUpgradeStatus1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain/{DomainName}/status"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetUpgradeStatusResponse>(),
            GetUpgradeStatus1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Upgrade Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsGetUpgradeStatusResponse"/> of <see cref="GetUpgradeStatus1Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves the latest status of the last upgrade or upgrade eligibility check that was performed on the domain.
    /// </remarks>
    public Task<ApiResult<EsGetUpgradeStatusResponse, GetUpgradeStatus1Error>> GetUpgradeStatus1AsResult(GetUpgradeStatus1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain/{DomainName}/status"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetUpgradeStatusResponse>(),
            GetUpgradeStatus1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Elasticsearch Instance Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListElasticsearchInstanceTypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListElasticsearchInstanceTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all Elasticsearch instance types that are supported for given ElasticsearchVersion
    /// </remarks>
    public Task<ListElasticsearchInstanceTypesResponse> ListElasticsearchInstanceTypes(ListElasticsearchInstanceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/instanceTypes/{ElasticsearchVersion}"),
            [new TemplateParam("ElasticsearchVersion", request.ElasticsearchVersion)],
            [
                new Param("domainName", request.DomainName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListElasticsearchInstanceTypesResponse>(),
            ListElasticsearchInstanceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Elasticsearch Instance Types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListElasticsearchInstanceTypesResponse"/> of <see cref="ListElasticsearchInstanceTypesError"/> instance.</returns>
    /// <remarks>
    /// List all Elasticsearch instance types that are supported for given ElasticsearchVersion
    /// </remarks>
    public Task<ApiResult<ListElasticsearchInstanceTypesResponse, ListElasticsearchInstanceTypesError>> ListElasticsearchInstanceTypesAsResult(ListElasticsearchInstanceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/instanceTypes/{ElasticsearchVersion}"),
            [new TemplateParam("ElasticsearchVersion", request.ElasticsearchVersion)],
            [
                new Param("domainName", request.DomainName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListElasticsearchInstanceTypesResponse>(),
            ListElasticsearchInstanceTypesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Elasticsearch Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListElasticsearchVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListElasticsearchVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List all supported Elasticsearch versions
    /// </remarks>
    public Task<ListElasticsearchVersionsResponse> ListElasticsearchVersions(ListElasticsearchVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/versions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListElasticsearchVersionsResponse>(),
            ListElasticsearchVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Elasticsearch Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListElasticsearchVersionsResponse"/> of <see cref="ListElasticsearchVersionsError"/> instance.</returns>
    /// <remarks>
    /// List all supported Elasticsearch versions
    /// </remarks>
    public Task<ApiResult<ListElasticsearchVersionsResponse, ListElasticsearchVersionsError>> ListElasticsearchVersionsAsResult(ListElasticsearchVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/versions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListElasticsearchVersionsResponse>(),
            ListElasticsearchVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListVpcEndpointAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpointAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about each Amazon Web Services principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<ListVpcEndpointAccessResponse> ListVpcEndpointAccess(ListVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/listVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointAccessResponse>(),
            ListVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVpcEndpointAccessResponse"/> of <see cref="ListVpcEndpointAccessError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about each Amazon Web Services principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<ListVpcEndpointAccessResponse, ListVpcEndpointAccessError>> ListVpcEndpointAccessAsResult(ListVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/listVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointAccessResponse>(),
            ListVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListVpcEndpointAccessResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpointAccess1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about each principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<EsListVpcEndpointAccessResponse> ListVpcEndpointAccess1(ListVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/listVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointAccessResponse>(),
            ListVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListVpcEndpointAccessResponse"/> of <see cref="ListVpcEndpointAccess1Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about each principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<EsListVpcEndpointAccessResponse, ListVpcEndpointAccess1Error>> ListVpcEndpointAccess1AsResult(ListVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/listVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointAccessResponse>(),
            ListVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListVpcEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current account and Region.
    /// </remarks>
    public Task<EsListVpcEndpointsResponse> ListVpcEndpoints(ListVpcEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints"),
            [],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointsResponse>(),
            ListVpcEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListVpcEndpointsResponse"/> of <see cref="ListVpcEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current account and Region.
    /// </remarks>
    public Task<ApiResult<EsListVpcEndpointsResponse, ListVpcEndpointsError>> ListVpcEndpointsAsResult(ListVpcEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints"),
            [],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointsResponse>(),
            ListVpcEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListVpcEndpointsForDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpointsForDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.
    /// </remarks>
    public Task<ListVpcEndpointsForDomainResponse> ListVpcEndpointsForDomain(ListVpcEndpointsForDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/vpcEndpoints"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointsForDomainResponse>(),
            ListVpcEndpointsForDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVpcEndpointsForDomainResponse"/> of <see cref="ListVpcEndpointsForDomainError"/> instance.</returns>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.
    /// </remarks>
    public Task<ApiResult<ListVpcEndpointsForDomainResponse, ListVpcEndpointsForDomainError>> ListVpcEndpointsForDomainAsResult(ListVpcEndpointsForDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/vpcEndpoints"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointsForDomainResponse>(),
            ListVpcEndpointsForDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsListVpcEndpointsForDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpointsForDomain1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.
    /// </remarks>
    public Task<EsListVpcEndpointsForDomainResponse> ListVpcEndpointsForDomain1(ListVpcEndpointsForDomain1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/vpcEndpoints"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointsForDomainResponse>(),
            ListVpcEndpointsForDomain1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListVpcEndpointsForDomainResponse"/> of <see cref="ListVpcEndpointsForDomain1Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.
    /// </remarks>
    public Task<ApiResult<EsListVpcEndpointsForDomainResponse, ListVpcEndpointsForDomain1Error>> ListVpcEndpointsForDomain1AsResult(ListVpcEndpointsForDomain1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/vpcEndpoints"),
            [new TemplateParam("DomainName", request.DomainName)],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsListVpcEndpointsForDomainResponse>(),
            ListVpcEndpointsForDomain1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Reserved Elasticsearch Instance Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PurchaseReservedElasticsearchInstanceOfferingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PurchaseReservedElasticsearchInstanceOfferingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to purchase reserved Elasticsearch instances.
    /// </remarks>
    public Task<PurchaseReservedElasticsearchInstanceOfferingResponse> PurchaseReservedElasticsearchInstanceOffering(PurchaseReservedElasticsearchInstanceOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/purchaseReservedInstanceOffering"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseReservedElasticsearchInstanceOfferingResponse>(),
            PurchaseReservedElasticsearchInstanceOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Reserved Elasticsearch Instance Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PurchaseReservedElasticsearchInstanceOfferingResponse"/> of <see cref="PurchaseReservedElasticsearchInstanceOfferingError"/> instance.</returns>
    /// <remarks>
    /// Allows you to purchase reserved Elasticsearch instances.
    /// </remarks>
    public Task<ApiResult<PurchaseReservedElasticsearchInstanceOfferingResponse, PurchaseReservedElasticsearchInstanceOfferingError>> PurchaseReservedElasticsearchInstanceOfferingAsResult(PurchaseReservedElasticsearchInstanceOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/purchaseReservedInstanceOffering"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseReservedElasticsearchInstanceOfferingResponse>(),
            PurchaseReservedElasticsearchInstanceOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RejectInboundCrossClusterSearchConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RejectInboundCrossClusterSearchConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the destination domain owner to reject an inbound cross-cluster search connection request.
    /// </remarks>
    public Task<RejectInboundCrossClusterSearchConnectionResponse> RejectInboundCrossClusterSearchConnection(RejectInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}/reject"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<RejectInboundCrossClusterSearchConnectionResponse>(),
            RejectInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Inbound Cross Cluster Search Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RejectInboundCrossClusterSearchConnectionResponse"/> of <see cref="RejectInboundCrossClusterSearchConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the destination domain owner to reject an inbound cross-cluster search connection request.
    /// </remarks>
    public Task<ApiResult<RejectInboundCrossClusterSearchConnectionResponse, RejectInboundCrossClusterSearchConnectionError>> RejectInboundCrossClusterSearchConnectionAsResult(RejectInboundCrossClusterSearchConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/ccs/inboundConnection/{CrossClusterSearchConnectionId}/reject"),
            [new TemplateParam("CrossClusterSearchConnectionId", request.CrossClusterSearchConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<RejectInboundCrossClusterSearchConnectionResponse>(),
            RejectInboundCrossClusterSearchConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeVpcEndpointAccessError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RevokeVpcEndpointAccess(RevokeVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/revokeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RevokeVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RevokeVpcEndpointAccessError"/> instance.</returns>
    /// <remarks>
    /// Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RevokeVpcEndpointAccessError>> RevokeVpcEndpointAccessAsResult(RevokeVpcEndpointAccessRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/revokeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RevokeVpcEndpointAccessError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeVpcEndpointAccess1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> RevokeVpcEndpointAccess1(RevokeVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/revokeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RevokeVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Vpc Endpoint Access
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="RevokeVpcEndpointAccess1Error"/> instance.</returns>
    /// <remarks>
    /// Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RevokeVpcEndpointAccess1Error>> RevokeVpcEndpointAccess1AsResult(RevokeVpcEndpointAccess1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/es/domain/{DomainName}/revokeVpcEndpointAccess"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RevokeVpcEndpointAccess1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Elasticsearch Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartElasticsearchServiceSoftwareUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartElasticsearchServiceSoftwareUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules a service software update for an Amazon ES domain.
    /// </remarks>
    public Task<StartElasticsearchServiceSoftwareUpdateResponse> StartElasticsearchServiceSoftwareUpdate(StartElasticsearchServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/serviceSoftwareUpdate/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartElasticsearchServiceSoftwareUpdateResponse>(),
            StartElasticsearchServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Elasticsearch Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartElasticsearchServiceSoftwareUpdateResponse"/> of <see cref="StartElasticsearchServiceSoftwareUpdateError"/> instance.</returns>
    /// <remarks>
    /// Schedules a service software update for an Amazon ES domain.
    /// </remarks>
    public Task<ApiResult<StartElasticsearchServiceSoftwareUpdateResponse, StartElasticsearchServiceSoftwareUpdateError>> StartElasticsearchServiceSoftwareUpdateAsResult(StartElasticsearchServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/serviceSoftwareUpdate/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartElasticsearchServiceSoftwareUpdateResponse>(),
            StartElasticsearchServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateElasticsearchDomainConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateElasticsearchDomainConfig2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.
    /// </remarks>
    public Task<UpdateElasticsearchDomainConfigResponse> UpdateElasticsearchDomainConfig2(UpdateElasticsearchDomainConfig2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateElasticsearchDomainConfigResponse>(),
            UpdateElasticsearchDomainConfig2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateElasticsearchDomainConfigResponse"/> of <see cref="UpdateElasticsearchDomainConfig2Error"/> instance.</returns>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.
    /// </remarks>
    public Task<ApiResult<UpdateElasticsearchDomainConfigResponse, UpdateElasticsearchDomainConfig2Error>> UpdateElasticsearchDomainConfig2AsResult(UpdateElasticsearchDomainConfig2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateElasticsearchDomainConfigResponse>(),
            UpdateElasticsearchDomainConfig2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateVpcEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateVpcEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<UpdateVpcEndpointResponse> UpdateVpcEndpoint(UpdateVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcEndpointResponse>(),
            UpdateVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateVpcEndpointResponse"/> of <see cref="UpdateVpcEndpointError"/> instance.</returns>
    /// <remarks>
    /// Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<UpdateVpcEndpointResponse, UpdateVpcEndpointError>> UpdateVpcEndpointAsResult(UpdateVpcEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/vpcEndpoints/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcEndpointResponse>(),
            UpdateVpcEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upgrade Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpgradeElasticsearchDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpgradeElasticsearchDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to either upgrade your domain or perform an Upgrade eligibility check to a compatible Elasticsearch version.
    /// </remarks>
    public Task<UpgradeElasticsearchDomainResponse> UpgradeElasticsearchDomain(UpgradeElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpgradeElasticsearchDomainResponse>(),
            UpgradeElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upgrade Elasticsearch Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpgradeElasticsearchDomainResponse"/> of <see cref="UpgradeElasticsearchDomainError"/> instance.</returns>
    /// <remarks>
    /// Allows you to either upgrade your domain or perform an Upgrade eligibility check to a compatible Elasticsearch version.
    /// </remarks>
    public Task<ApiResult<UpgradeElasticsearchDomainResponse, UpgradeElasticsearchDomainError>> UpgradeElasticsearchDomainAsResult(UpgradeElasticsearchDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/upgradeDomain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpgradeElasticsearchDomainResponse>(),
            UpgradeElasticsearchDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
