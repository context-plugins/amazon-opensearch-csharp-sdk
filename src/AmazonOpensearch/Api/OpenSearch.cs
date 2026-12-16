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
using AmazonOpensearch.Requests.OpenSearch;

namespace AmazonOpensearch.Api;

public sealed class OpenSearch
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OpenSearch(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddDirectQueryDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddDirectQueryDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a new data source in Amazon OpenSearch Service so that you can perform direct queries on external data.
    /// </remarks>
    public Task<AddDirectQueryDataSourceResponse> AddDirectQueryDataSource(AddDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/directQueryDataSource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddDirectQueryDataSourceResponse>(),
            AddDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddDirectQueryDataSourceResponse"/> of <see cref="AddDirectQueryDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Adds a new data source in Amazon OpenSearch Service so that you can perform direct queries on external data.
    /// </remarks>
    public Task<ApiResult<AddDirectQueryDataSourceResponse, AddDirectQueryDataSourceError>> AddDirectQueryDataSourceAsResult(AddDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/directQueryDataSource"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddDirectQueryDataSourceResponse>(),
            AddDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelServiceSoftwareUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelServiceSoftwareUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a scheduled service software update for an Amazon OpenSearch Service domain. You can only perform this operation before the AutomatedUpdateDate and when the domain's UpdateStatus is PENDING_UPDATE. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<CancelServiceSoftwareUpdateResponse> CancelServiceSoftwareUpdate(CancelServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/serviceSoftwareUpdate/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelServiceSoftwareUpdateResponse>(),
            CancelServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelServiceSoftwareUpdateResponse"/> of <see cref="CancelServiceSoftwareUpdateError"/> instance.</returns>
    /// <remarks>
    /// Cancels a scheduled service software update for an Amazon OpenSearch Service domain. You can only perform this operation before the AutomatedUpdateDate and when the domain's UpdateStatus is PENDING_UPDATE. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<CancelServiceSoftwareUpdateResponse, CancelServiceSoftwareUpdateError>> CancelServiceSoftwareUpdateAsResult(CancelServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/serviceSoftwareUpdate/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelServiceSoftwareUpdateResponse>(),
            CancelServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Compare Domain Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompareDomainConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareDomainConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compares the metadata of two domains and reports where they differ. Use this operation to check that a secondary domain is configured consistently with its primary before you rely on it, because replication copies index data but does not copy domain metadata such as index templates, ingest pipelines, or security roles. You choose which categories to compare. The response reports, for each category, how many items match, how many exist on only one domain, and which fields diverge.
    /// </remarks>
    public Task<CompareDomainConfigurationResponse> CompareDomainConfiguration(CompareDomainConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/compareDomainConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompareDomainConfigurationResponse>(),
            CompareDomainConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Compare Domain Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CompareDomainConfigurationResponse"/> of <see cref="CompareDomainConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Compares the metadata of two domains and reports where they differ. Use this operation to check that a secondary domain is configured consistently with its primary before you rely on it, because replication copies index data but does not copy domain metadata such as index templates, ingest pipelines, or security roles. You choose which categories to compare. The response reports, for each category, how many items match, how many exist on only one domain, and which fields diverge.
    /// </remarks>
    public Task<ApiResult<CompareDomainConfigurationResponse, CompareDomainConfigurationError>> CompareDomainConfigurationAsResult(CompareDomainConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/compareDomainConfiguration"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CompareDomainConfigurationResponse>(),
            CompareDomainConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an OpenSearch UI application. For more information, see Using the OpenSearch user interface in Amazon OpenSearch Service.
    /// </remarks>
    public Task<CreateApplicationResponse> CreateApplication(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateApplicationResponse"/> of <see cref="CreateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Creates an OpenSearch UI application. For more information, see Using the OpenSearch user interface in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service domain. For more information, see Creating and managing Amazon OpenSearch Service domains.
    /// </remarks>
    public Task<CreateDomainResponse> CreateDomain(CreateDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainResponse>(),
            CreateDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDomainResponse"/> of <see cref="CreateDomainError"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service domain. For more information, see Creating and managing Amazon OpenSearch Service domains.
    /// </remarks>
    public Task<ApiResult<CreateDomainResponse, CreateDomainError>> CreateDomainAsResult(CreateDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDomainResponse>(),
            CreateDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Outbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateOutboundConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOutboundConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new cross-cluster search connection from a source Amazon OpenSearch Service domain to a destination domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<CreateOutboundConnectionResponse> CreateOutboundConnection(CreateOutboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/outboundConnection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOutboundConnectionResponse>(),
            CreateOutboundConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Outbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateOutboundConnectionResponse"/> of <see cref="CreateOutboundConnectionError"/> instance.</returns>
    /// <remarks>
    /// Creates a new cross-cluster search connection from a source Amazon OpenSearch Service domain to a destination domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<CreateOutboundConnectionResponse, CreateOutboundConnectionError>> CreateOutboundConnectionAsResult(CreateOutboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/outboundConnection"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateOutboundConnectionResponse>(),
            CreateOutboundConnectionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVpcEndpoint2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service-managed VPC endpoint.
    /// </remarks>
    public Task<CreateVpcEndpointResponse> CreateVpcEndpoint2(CreateVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcEndpointResponse>(),
            CreateVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateVpcEndpointResponse"/> of <see cref="CreateVpcEndpoint2Error"/> instance.</returns>
    /// <remarks>
    /// Creates an Amazon OpenSearch Service-managed VPC endpoint.
    /// </remarks>
    public Task<ApiResult<CreateVpcEndpointResponse, CreateVpcEndpoint2Error>> CreateVpcEndpoint2AsResult(CreateVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateVpcEndpointResponse>(),
            CreateVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specified OpenSearch application.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteApplication(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteApplicationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a specified OpenSearch application.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDirectQueryDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a previously configured direct query data source from Amazon OpenSearch Service.
    /// </remarks>
    public Task<string> DeleteDirectQueryDataSource(DeleteDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteDirectQueryDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Deletes a previously configured direct query data source from Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<string, DeleteDirectQueryDataSourceError>> DeleteDirectQueryDataSourceAsResult(DeleteDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service domain and all of its data. You can't recover a domain after you delete it.
    /// </remarks>
    public Task<DeleteDomainResponse> DeleteDomain(DeleteDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainResponse>(),
            DeleteDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDomainResponse"/> of <see cref="DeleteDomainError"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service domain and all of its data. You can't recover a domain after you delete it.
    /// </remarks>
    public Task<ApiResult<DeleteDomainResponse, DeleteDomainError>> DeleteDomainAsResult(DeleteDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDomainResponse>(),
            DeleteDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Inbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteInboundConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteInboundConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the destination Amazon OpenSearch Service domain owner to delete an existing inbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DeleteInboundConnectionResponse> DeleteInboundConnection(DeleteInboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/cc/inboundConnection/{ConnectionId}"),
            [new TemplateParam("ConnectionId", request.ConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteInboundConnectionResponse>(),
            DeleteInboundConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Inbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteInboundConnectionResponse"/> of <see cref="DeleteInboundConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the destination Amazon OpenSearch Service domain owner to delete an existing inbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DeleteInboundConnectionResponse, DeleteInboundConnectionError>> DeleteInboundConnectionAsResult(DeleteInboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/cc/inboundConnection/{ConnectionId}"),
            [new TemplateParam("ConnectionId", request.ConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteInboundConnectionResponse>(),
            DeleteInboundConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Outbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteOutboundConnectionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteOutboundConnectionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows the source Amazon OpenSearch Service domain owner to delete an existing outbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DeleteOutboundConnectionResponse> DeleteOutboundConnection(DeleteOutboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/cc/outboundConnection/{ConnectionId}"),
            [new TemplateParam("ConnectionId", request.ConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteOutboundConnectionResponse>(),
            DeleteOutboundConnectionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Outbound Connection
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteOutboundConnectionResponse"/> of <see cref="DeleteOutboundConnectionError"/> instance.</returns>
    /// <remarks>
    /// Allows the source Amazon OpenSearch Service domain owner to delete an existing outbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DeleteOutboundConnectionResponse, DeleteOutboundConnectionError>> DeleteOutboundConnectionAsResult(DeleteOutboundConnectionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/cc/outboundConnection/{ConnectionId}"),
            [new TemplateParam("ConnectionId", request.ConnectionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteOutboundConnectionResponse>(),
            DeleteOutboundConnectionError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVpcEndpoint2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<DeleteVpcEndpointResponse> DeleteVpcEndpoint2(DeleteVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/{VpcEndpointId}"),
            [new TemplateParam("VpcEndpointId", request.VpcEndpointId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcEndpointResponse>(),
            DeleteVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteVpcEndpointResponse"/> of <see cref="DeleteVpcEndpoint2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<DeleteVpcEndpointResponse, DeleteVpcEndpoint2Error>> DeleteVpcEndpoint2AsResult(DeleteVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/{VpcEndpointId}"),
            [new TemplateParam("VpcEndpointId", request.VpcEndpointId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteVpcEndpointResponse>(),
            DeleteVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the domain configuration for the specified Amazon OpenSearch Service domain, including the domain ID, domain service endpoint, and domain ARN.
    /// </remarks>
    public Task<DescribeDomainResponse> DescribeDomain(DescribeDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainResponse>(),
            DescribeDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainResponse"/> of <see cref="DescribeDomainError"/> instance.</returns>
    /// <remarks>
    /// Describes the domain configuration for the specified Amazon OpenSearch Service domain, including the domain ID, domain service endpoint, and domain ARN.
    /// </remarks>
    public Task<ApiResult<DescribeDomainResponse, DescribeDomainError>> DescribeDomainAsResult(DescribeDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainResponse>(),
            DescribeDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns domain configuration information about the specified Amazon OpenSearch Service domains.
    /// </remarks>
    public Task<DescribeDomainsResponse> DescribeDomains(DescribeDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain-info"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDomainsResponse>(),
            DescribeDomainsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domains
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainsResponse"/> of <see cref="DescribeDomainsError"/> instance.</returns>
    /// <remarks>
    /// Returns domain configuration information about the specified Amazon OpenSearch Service domains.
    /// </remarks>
    public Task<ApiResult<DescribeDomainsResponse, DescribeDomainsError>> DescribeDomainsAsResult(DescribeDomainsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain-info"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeDomainsResponse>(),
            DescribeDomainsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Inbound Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInboundConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInboundConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the inbound cross-cluster search connections for a destination (remote) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeInboundConnectionsResponse> DescribeInboundConnections(DescribeInboundConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/inboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInboundConnectionsResponse>(),
            DescribeInboundConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Inbound Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInboundConnectionsResponse"/> of <see cref="DescribeInboundConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the inbound cross-cluster search connections for a destination (remote) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeInboundConnectionsResponse, DescribeInboundConnectionsError>> DescribeInboundConnectionsAsResult(DescribeInboundConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/inboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInboundConnectionsResponse>(),
            DescribeInboundConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Insight Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInsightDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInsightDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the details of an existing insight for an Amazon OpenSearch Service domain. Returns detailed fields associated with the specified insight, such as text descriptions and metric data.
    /// </remarks>
    public Task<DescribeInsightDetailsResponse> DescribeInsightDetails(DescribeInsightDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insight-details"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInsightDetailsResponse>(),
            DescribeInsightDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Insight Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInsightDetailsResponse"/> of <see cref="DescribeInsightDetailsError"/> instance.</returns>
    /// <remarks>
    /// Describes the details of an existing insight for an Amazon OpenSearch Service domain. Returns detailed fields associated with the specified insight, such as text descriptions and metric data.
    /// </remarks>
    public Task<ApiResult<DescribeInsightDetailsResponse, DescribeInsightDetailsError>> DescribeInsightDetailsAsResult(DescribeInsightDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insight-details"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeInsightDetailsResponse>(),
            DescribeInsightDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Type Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeInstanceTypeLimitsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeInstanceTypeLimitsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the instance count, storage, and master node limits for a given OpenSearch or Elasticsearch version and instance type.
    /// </remarks>
    public Task<DescribeInstanceTypeLimitsResponse> DescribeInstanceTypeLimits(DescribeInstanceTypeLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/instanceTypeLimits/{EngineVersion}/{InstanceType}"),
            [
                new TemplateParam("InstanceType", request.InstanceType),
                new TemplateParam("EngineVersion", request.EngineVersion),
            ],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceTypeLimitsResponse>(),
            DescribeInstanceTypeLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Instance Type Limits
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeInstanceTypeLimitsResponse"/> of <see cref="DescribeInstanceTypeLimitsError"/> instance.</returns>
    /// <remarks>
    /// Describes the instance count, storage, and master node limits for a given OpenSearch or Elasticsearch version and instance type.
    /// </remarks>
    public Task<ApiResult<DescribeInstanceTypeLimitsResponse, DescribeInstanceTypeLimitsError>> DescribeInstanceTypeLimitsAsResult(DescribeInstanceTypeLimitsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/instanceTypeLimits/{EngineVersion}/{InstanceType}"),
            [
                new TemplateParam("InstanceType", request.InstanceType),
                new TemplateParam("EngineVersion", request.EngineVersion),
            ],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeInstanceTypeLimitsResponse>(),
            DescribeInstanceTypeLimitsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Outbound Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeOutboundConnectionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeOutboundConnectionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the outbound cross-cluster connections for a local (source) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeOutboundConnectionsResponse> DescribeOutboundConnections(DescribeOutboundConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/outboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeOutboundConnectionsResponse>(),
            DescribeOutboundConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Outbound Connections
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeOutboundConnectionsResponse"/> of <see cref="DescribeOutboundConnectionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the outbound cross-cluster connections for a local (source) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeOutboundConnectionsResponse, DescribeOutboundConnectionsError>> DescribeOutboundConnectionsAsResult(DescribeOutboundConnectionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/cc/outboundConnection/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeOutboundConnectionsResponse>(),
            DescribeOutboundConnectionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Instance Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReservedInstanceOfferingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReservedInstanceOfferingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the available Amazon OpenSearch Service Reserved Instance offerings for a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeReservedInstanceOfferingsResponse> DescribeReservedInstanceOfferings(DescribeReservedInstanceOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/reservedInstanceOfferings"),
            [],
            [
                new Param("offeringId", request.OfferingId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedInstanceOfferingsResponse>(),
            DescribeReservedInstanceOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Instance Offerings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeReservedInstanceOfferingsResponse"/> of <see cref="DescribeReservedInstanceOfferingsError"/> instance.</returns>
    /// <remarks>
    /// Describes the available Amazon OpenSearch Service Reserved Instance offerings for a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeReservedInstanceOfferingsResponse, DescribeReservedInstanceOfferingsError>> DescribeReservedInstanceOfferingsAsResult(DescribeReservedInstanceOfferingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/reservedInstanceOfferings"),
            [],
            [
                new Param("offeringId", request.OfferingId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedInstanceOfferingsResponse>(),
            DescribeReservedInstanceOfferingsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeReservedInstancesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeReservedInstancesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the Amazon OpenSearch Service instances that you have reserved in a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribeReservedInstancesResponse> DescribeReservedInstances(DescribeReservedInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/reservedInstances"),
            [],
            [
                new Param("reservationId", request.ReservationId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedInstancesResponse>(),
            DescribeReservedInstancesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Reserved Instances
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeReservedInstancesResponse"/> of <see cref="DescribeReservedInstancesError"/> instance.</returns>
    /// <remarks>
    /// Describes the Amazon OpenSearch Service instances that you have reserved in a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribeReservedInstancesResponse, DescribeReservedInstancesError>> DescribeReservedInstancesAsResult(DescribeReservedInstancesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/reservedInstances"),
            [],
            [
                new Param("reservationId", request.ReservationId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeReservedInstancesResponse>(),
            DescribeReservedInstancesError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeVpcEndpoints2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes one or more Amazon OpenSearch Service-managed VPC endpoints.
    /// </remarks>
    public Task<DescribeVpcEndpointsResponse> DescribeVpcEndpoints2(DescribeVpcEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeVpcEndpointsResponse>(),
            DescribeVpcEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeVpcEndpointsResponse"/> of <see cref="DescribeVpcEndpoints2Error"/> instance.</returns>
    /// <remarks>
    /// Describes one or more Amazon OpenSearch Service-managed VPC endpoints.
    /// </remarks>
    public Task<ApiResult<DescribeVpcEndpointsResponse, DescribeVpcEndpoints2Error>> DescribeVpcEndpoints2AsResult(DescribeVpcEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribeVpcEndpointsResponse>(),
            DescribeVpcEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the configuration and status of an existing OpenSearch application.
    /// </remarks>
    public Task<GetApplicationResponse> GetApplication(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetApplicationResponse"/> of <see cref="GetApplicationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the configuration and status of an existing OpenSearch application.
    /// </remarks>
    public Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Compatible Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCompatibleVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCompatibleVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a map of OpenSearch or Elasticsearch versions and the versions you can upgrade them to.
    /// </remarks>
    public Task<GetCompatibleVersionsResponse> GetCompatibleVersions(GetCompatibleVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/compatibleVersions"),
            [],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleVersionsResponse>(),
            GetCompatibleVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Compatible Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCompatibleVersionsResponse"/> of <see cref="GetCompatibleVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a map of OpenSearch or Elasticsearch versions and the versions you can upgrade them to.
    /// </remarks>
    public Task<ApiResult<GetCompatibleVersionsResponse, GetCompatibleVersionsError>> GetCompatibleVersionsAsResult(GetCompatibleVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/compatibleVersions"),
            [],
            [new Param("domainName", request.DomainName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCompatibleVersionsResponse>(),
            GetCompatibleVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Default Application Setting
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDefaultApplicationSettingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDefaultApplicationSettingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the ARN of the current default application. If the default application isn't set, the operation returns a resource not found error.
    /// </remarks>
    public Task<GetDefaultApplicationSettingResponse> GetDefaultApplicationSetting(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/defaultApplicationSetting"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDefaultApplicationSettingResponse>(),
            GetDefaultApplicationSettingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Default Application Setting
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDefaultApplicationSettingResponse"/> of <see cref="GetDefaultApplicationSettingError"/> instance.</returns>
    /// <remarks>
    /// Gets the ARN of the current default application. If the default application isn't set, the operation returns a resource not found error.
    /// </remarks>
    public Task<ApiResult<GetDefaultApplicationSettingResponse, GetDefaultApplicationSettingError>> GetDefaultApplicationSettingAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/defaultApplicationSetting"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDefaultApplicationSettingResponse>(),
            GetDefaultApplicationSettingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDirectQueryDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDirectQueryDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed configuration information for a specific direct query data source in Amazon OpenSearch Service.
    /// </remarks>
    public Task<GetDirectQueryDataSourceResponse> GetDirectQueryDataSource(GetDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDirectQueryDataSourceResponse>(),
            GetDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDirectQueryDataSourceResponse"/> of <see cref="GetDirectQueryDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Returns detailed configuration information for a specific direct query data source in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<GetDirectQueryDataSourceResponse, GetDirectQueryDataSourceError>> GetDirectQueryDataSourceAsResult(GetDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDirectQueryDataSourceResponse>(),
            GetDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Migration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMigrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMigrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the current status and progress of a migration job, including the number of exported and imported objects and error details if the migration failed.
    /// </remarks>
    public Task<GetMigrationResponse> GetMigration(GetMigrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations/{migrationId}"),
            [new TemplateParam("migrationId", request.MigrationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMigrationResponse>(),
            GetMigrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Migration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetMigrationResponse"/> of <see cref="GetMigrationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the current status and progress of a migration job, including the number of exported and imported objects and error details if the migration failed.
    /// </remarks>
    public Task<ApiResult<GetMigrationResponse, GetMigrationError>> GetMigrationAsResult(GetMigrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations/{migrationId}"),
            [new TemplateParam("migrationId", request.MigrationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMigrationResponse>(),
            GetMigrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Insight Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="InsightFeedbackResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InsightFeedbackError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Submits feedback for an existing insight in an Amazon OpenSearch Service domain. Allows users to provide a thumbs up or thumbs down rating and optional text feedback for a specific insight.
    /// </remarks>
    public Task<InsightFeedbackResponse> InsightFeedback(InsightFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insight-feedback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InsightFeedbackResponse>(),
            InsightFeedbackError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Insight Feedback
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="InsightFeedbackResponse"/> of <see cref="InsightFeedbackError"/> instance.</returns>
    /// <remarks>
    /// Submits feedback for an existing insight in an Amazon OpenSearch Service domain. Allows users to provide a thumbs up or thumbs down rating and optional text feedback for a specific insight.
    /// </remarks>
    public Task<ApiResult<InsightFeedbackResponse, InsightFeedbackError>> InsightFeedbackAsResult(InsightFeedbackRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insight-feedback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<InsightFeedbackResponse>(),
            InsightFeedbackError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApplicationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all OpenSearch applications under your account.
    /// </remarks>
    public Task<ListApplicationsResponse> ListApplications(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/list-applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("statuses", request.Statuses),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListApplicationsResponse"/> of <see cref="ListApplicationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all OpenSearch applications under your account.
    /// </remarks>
    public Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/list-applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("statuses", request.Statuses),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Direct Query Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDirectQueryDataSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDirectQueryDataSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists an inventory of all the direct query data sources that you have configured within Amazon OpenSearch Service.
    /// </remarks>
    public Task<ListDirectQueryDataSourcesResponse> ListDirectQueryDataSources(ListDirectQueryDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/directQueryDataSource"),
            [],
            [new Param("nexttoken", request.Nexttoken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDirectQueryDataSourcesResponse>(),
            ListDirectQueryDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Direct Query Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDirectQueryDataSourcesResponse"/> of <see cref="ListDirectQueryDataSourcesError"/> instance.</returns>
    /// <remarks>
    /// Lists an inventory of all the direct query data sources that you have configured within Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<ListDirectQueryDataSourcesResponse, ListDirectQueryDataSourcesError>> ListDirectQueryDataSourcesAsResult(ListDirectQueryDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/directQueryDataSource"),
            [],
            [new Param("nexttoken", request.Nexttoken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDirectQueryDataSourcesResponse>(),
            ListDirectQueryDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInsightsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInsightsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists insights for an Amazon OpenSearch Service domain or Amazon Web Services account. Returns a paginated list of insights based on the specified entity, filters, time range, and sort order.
    /// </remarks>
    public Task<ListInsightsResponse> ListInsights(ListInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListInsightsResponse>(),
            ListInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInsightsResponse"/> of <see cref="ListInsightsError"/> instance.</returns>
    /// <remarks>
    /// Lists insights for an Amazon OpenSearch Service domain or Amazon Web Services account. Returns a paginated list of insights based on the specified entity, filters, time range, and sort order.
    /// </remarks>
    public Task<ApiResult<ListInsightsResponse, ListInsightsError>> ListInsightsAsResult(ListInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/insights"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListInsightsResponse>(),
            ListInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Type Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListInstanceTypeDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListInstanceTypeDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all instance types and available features for a given OpenSearch or Elasticsearch version.
    /// </remarks>
    public Task<ListInstanceTypeDetailsResponse> ListInstanceTypeDetails(ListInstanceTypeDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/instanceTypeDetails/{EngineVersion}"),
            [new TemplateParam("EngineVersion", request.EngineVersion)],
            [
                new Param("domainName", request.DomainName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("retrieveAZs", request.RetrieveAZs),
                new Param("instanceType", request.InstanceType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceTypeDetailsResponse>(),
            ListInstanceTypeDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Instance Type Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListInstanceTypeDetailsResponse"/> of <see cref="ListInstanceTypeDetailsError"/> instance.</returns>
    /// <remarks>
    /// Lists all instance types and available features for a given OpenSearch or Elasticsearch version.
    /// </remarks>
    public Task<ApiResult<ListInstanceTypeDetailsResponse, ListInstanceTypeDetailsError>> ListInstanceTypeDetailsAsResult(ListInstanceTypeDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/instanceTypeDetails/{EngineVersion}"),
            [new TemplateParam("EngineVersion", request.EngineVersion)],
            [
                new Param("domainName", request.DomainName),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("retrieveAZs", request.RetrieveAZs),
                new Param("instanceType", request.InstanceType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListInstanceTypeDetailsResponse>(),
            ListInstanceTypeDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Migrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMigrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMigrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists migration jobs for an Amazon OpenSearch Service application. You can filter results by migration status. Use pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<ListMigrationsResponse> ListMigrations(ListMigrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations"),
            [],
            [
                new Param("applicationId", request.ApplicationId),
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMigrationsResponse>(),
            ListMigrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Migrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListMigrationsResponse"/> of <see cref="ListMigrationsError"/> instance.</returns>
    /// <remarks>
    /// Lists migration jobs for an Amazon OpenSearch Service application. You can filter results by migration status. Use pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<ApiResult<ListMigrationsResponse, ListMigrationsError>> ListMigrationsAsResult(ListMigrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations"),
            [],
            [
                new Param("applicationId", request.ApplicationId),
                new Param("status", request.Status),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMigrationsResponse>(),
            ListMigrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all versions of OpenSearch and Elasticsearch that Amazon OpenSearch Service supports.
    /// </remarks>
    public Task<ListVersionsResponse> ListVersions(ListVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/versions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVersionsResponse>(),
            ListVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVersionsResponse"/> of <see cref="ListVersionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all versions of OpenSearch and Elasticsearch that Amazon OpenSearch Service supports.
    /// </remarks>
    public Task<ApiResult<ListVersionsResponse, ListVersionsError>> ListVersionsAsResult(ListVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/versions"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVersionsResponse>(),
            ListVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListVpcEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVpcEndpoints2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current Amazon Web Services account and Region.
    /// </remarks>
    public Task<ListVpcEndpointsResponse> ListVpcEndpoints2(ListVpcEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints"),
            [],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointsResponse>(),
            ListVpcEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Vpc Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListVpcEndpointsResponse"/> of <see cref="ListVpcEndpoints2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current Amazon Web Services account and Region.
    /// </remarks>
    public Task<ApiResult<ListVpcEndpointsResponse, ListVpcEndpoints2Error>> ListVpcEndpoints2AsResult(ListVpcEndpoints2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints"),
            [],
            [new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListVpcEndpointsResponse>(),
            ListVpcEndpoints2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Reserved Instance Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PurchaseReservedInstanceOfferingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PurchaseReservedInstanceOfferingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to purchase Amazon OpenSearch Service Reserved Instances.
    /// </remarks>
    public Task<PurchaseReservedInstanceOfferingResponse> PurchaseReservedInstanceOffering(PurchaseReservedInstanceOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/purchaseReservedInstanceOffering"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseReservedInstanceOfferingResponse>(),
            PurchaseReservedInstanceOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Purchase Reserved Instance Offering
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PurchaseReservedInstanceOfferingResponse"/> of <see cref="PurchaseReservedInstanceOfferingError"/> instance.</returns>
    /// <remarks>
    /// Allows you to purchase Amazon OpenSearch Service Reserved Instances.
    /// </remarks>
    public Task<ApiResult<PurchaseReservedInstanceOfferingResponse, PurchaseReservedInstanceOfferingError>> PurchaseReservedInstanceOfferingAsResult(PurchaseReservedInstanceOfferingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/purchaseReservedInstanceOffering"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PurchaseReservedInstanceOfferingResponse>(),
            PurchaseReservedInstanceOfferingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Default Application Setting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PutDefaultApplicationSettingResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutDefaultApplicationSettingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sets the default application to the application with the specified ARN. To remove the default application, use the GetDefaultApplicationSetting operation to get the current default and then call the PutDefaultApplicationSetting with the current applications ARN and the setAsDefault parameter set to false.
    /// </remarks>
    public Task<PutDefaultApplicationSettingResponse> PutDefaultApplicationSetting(PutDefaultApplicationSettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/defaultApplicationSetting"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDefaultApplicationSettingResponse>(),
            PutDefaultApplicationSettingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Put Default Application Setting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PutDefaultApplicationSettingResponse"/> of <see cref="PutDefaultApplicationSettingError"/> instance.</returns>
    /// <remarks>
    /// Sets the default application to the application with the specified ARN. To remove the default application, use the GetDefaultApplicationSetting operation to get the current default and then call the PutDefaultApplicationSetting with the current applications ARN and the setAsDefault parameter set to false.
    /// </remarks>
    public Task<ApiResult<PutDefaultApplicationSettingResponse, PutDefaultApplicationSettingError>> PutDefaultApplicationSettingAsResult(PutDefaultApplicationSettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/defaultApplicationSetting"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PutDefaultApplicationSettingResponse>(),
            PutDefaultApplicationSettingError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rollback Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RollbackServiceSoftwareUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RollbackServiceSoftwareUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rolls back a service software update for a domain to the previous version. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<RollbackServiceSoftwareUpdateResponse> RollbackServiceSoftwareUpdate(RollbackServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/serviceSoftwareUpdate/rollback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RollbackServiceSoftwareUpdateResponse>(),
            RollbackServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rollback Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RollbackServiceSoftwareUpdateResponse"/> of <see cref="RollbackServiceSoftwareUpdateError"/> instance.</returns>
    /// <remarks>
    /// Rolls back a service software update for a domain to the previous version. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<RollbackServiceSoftwareUpdateResponse, RollbackServiceSoftwareUpdateError>> RollbackServiceSoftwareUpdateAsResult(RollbackServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/serviceSoftwareUpdate/rollback"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RollbackServiceSoftwareUpdateResponse>(),
            RollbackServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Migration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartMigrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartMigrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates a migration job to migrate saved objects from a data source to an Amazon OpenSearch Service application workspace. Saved objects include dashboards, visualizations, index patterns, and searches. You can specify export filters to control the scope of the migration and a conflict resolution strategy for handling existing objects in the target workspace.
    /// </remarks>
    public Task<StartMigrationResponse> StartMigration(StartMigrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartMigrationResponse>(),
            StartMigrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Migration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartMigrationResponse"/> of <see cref="StartMigrationError"/> instance.</returns>
    /// <remarks>
    /// Initiates a migration job to migrate saved objects from a data source to an Amazon OpenSearch Service application workspace. Saved objects include dashboards, visualizations, index patterns, and searches. You can specify export filters to control the scope of the migration and a conflict resolution strategy for handling existing objects in the target workspace.
    /// </remarks>
    public Task<ApiResult<StartMigrationResponse, StartMigrationError>> StartMigrationAsResult(StartMigrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/app-migrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartMigrationResponse>(),
            StartMigrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartServiceSoftwareUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartServiceSoftwareUpdateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules a service software update for an Amazon OpenSearch Service domain. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<StartServiceSoftwareUpdateResponse> StartServiceSoftwareUpdate(StartServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/serviceSoftwareUpdate/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartServiceSoftwareUpdateResponse>(),
            StartServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Service Software Update
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartServiceSoftwareUpdateResponse"/> of <see cref="StartServiceSoftwareUpdateError"/> instance.</returns>
    /// <remarks>
    /// Schedules a service software update for an Amazon OpenSearch Service domain. For more information, see Service software updates in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<StartServiceSoftwareUpdateResponse, StartServiceSoftwareUpdateError>> StartServiceSoftwareUpdateAsResult(StartServiceSoftwareUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/serviceSoftwareUpdate/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartServiceSoftwareUpdateResponse>(),
            StartServiceSoftwareUpdateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration and settings of an existing OpenSearch application.
    /// </remarks>
    public Task<UpdateApplicationResponse> UpdateApplication(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateApplicationResponse"/> of <see cref="UpdateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration and settings of an existing OpenSearch application.
    /// </remarks>
    public Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/application/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDirectQueryDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDirectQueryDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configuration or properties of an existing direct query data source in Amazon OpenSearch Service.
    /// </remarks>
    public Task<UpdateDirectQueryDataSourceResponse> UpdateDirectQueryDataSource(UpdateDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDirectQueryDataSourceResponse>(),
            UpdateDirectQueryDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Direct Query Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDirectQueryDataSourceResponse"/> of <see cref="UpdateDirectQueryDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Updates the configuration or properties of an existing direct query data source in Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<UpdateDirectQueryDataSourceResponse, UpdateDirectQueryDataSourceError>> UpdateDirectQueryDataSourceAsResult(UpdateDirectQueryDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/directQueryDataSource/{DataSourceName}"),
            [new TemplateParam("DataSourceName", request.DataSourceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDirectQueryDataSourceResponse>(),
            UpdateDirectQueryDataSourceError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateVpcEndpoint2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<UpdateVpcEndpointResponse> UpdateVpcEndpoint2(UpdateVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcEndpointResponse>(),
            UpdateVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Vpc Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateVpcEndpointResponse"/> of <see cref="UpdateVpcEndpoint2Error"/> instance.</returns>
    /// <remarks>
    /// Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.
    /// </remarks>
    public Task<ApiResult<UpdateVpcEndpointResponse, UpdateVpcEndpoint2Error>> UpdateVpcEndpoint2AsResult(UpdateVpcEndpoint2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/vpcEndpoints/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateVpcEndpointResponse>(),
            UpdateVpcEndpoint2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upgrade Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpgradeDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpgradeDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Allows you to either upgrade your Amazon OpenSearch Service domain or perform an upgrade eligibility check to a compatible version of OpenSearch or Elasticsearch.
    /// </remarks>
    public Task<UpgradeDomainResponse> UpgradeDomain(UpgradeDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/upgradeDomain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpgradeDomainResponse>(),
            UpgradeDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upgrade Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpgradeDomainResponse"/> of <see cref="UpgradeDomainError"/> instance.</returns>
    /// <remarks>
    /// Allows you to either upgrade your Amazon OpenSearch Service domain or perform an upgrade eligibility check to a compatible version of OpenSearch or Elasticsearch.
    /// </remarks>
    public Task<ApiResult<UpgradeDomainResponse, UpgradeDomainError>> UpgradeDomainAsResult(UpgradeDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/upgradeDomain"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpgradeDomainResponse>(),
            UpgradeDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
