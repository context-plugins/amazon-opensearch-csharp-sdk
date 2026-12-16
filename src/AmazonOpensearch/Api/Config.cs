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
using AmazonOpensearch.Requests.Config;

namespace AmazonOpensearch.Api;

public sealed class Config
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Config(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Domain Config Change
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelDomainConfigChangeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelDomainConfigChangeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a pending configuration change on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<CancelDomainConfigChangeResponse> CancelDomainConfigChange(CancelDomainConfigChangeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/config/cancel"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelDomainConfigChangeResponse>(),
            CancelDomainConfigChangeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Domain Config Change
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelDomainConfigChangeResponse"/> of <see cref="CancelDomainConfigChangeError"/> instance.</returns>
    /// <remarks>
    /// Cancels a pending configuration change on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<CancelDomainConfigChangeResponse, CancelDomainConfigChangeError>> CancelDomainConfigChangeAsResult(CancelDomainConfigChangeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/config/cancel"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelDomainConfigChangeResponse>(),
            CancelDomainConfigChangeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Domain Config Change
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelDomainConfigChangeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelDomainConfigChange1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a pending configuration change on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<CancelDomainConfigChangeResponse> CancelDomainConfigChange1(CancelDomainConfigChange1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config/cancel"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelDomainConfigChangeResponse>(),
            CancelDomainConfigChange1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Domain Config Change
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelDomainConfigChangeResponse"/> of <see cref="CancelDomainConfigChange1Error"/> instance.</returns>
    /// <remarks>
    /// Cancels a pending configuration change on an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<CancelDomainConfigChangeResponse, CancelDomainConfigChange1Error>> CancelDomainConfigChange1AsResult(CancelDomainConfigChange1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/es/domain/{DomainName}/config/cancel"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelDomainConfigChangeResponse>(),
            CancelDomainConfigChange1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeDomainConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDomainConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the configuration of an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<DescribeDomainConfigResponse> DescribeDomainConfig(DescribeDomainConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainConfigResponse>(),
            DescribeDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeDomainConfigResponse"/> of <see cref="DescribeDomainConfigError"/> instance.</returns>
    /// <remarks>
    /// Returns the configuration of an Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<DescribeDomainConfigResponse, DescribeDomainConfigError>> DescribeDomainConfigAsResult(DescribeDomainConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeDomainConfigResponse>(),
            DescribeDomainConfigError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeElasticsearchDomainConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.
    /// </remarks>
    public Task<DescribeElasticsearchDomainConfigResponse> DescribeElasticsearchDomainConfig(DescribeElasticsearchDomainConfigRequest request,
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
            DescribeElasticsearchDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeElasticsearchDomainConfigResponse"/> of <see cref="DescribeElasticsearchDomainConfigError"/> instance.</returns>
    /// <remarks>
    /// Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.
    /// </remarks>
    public Task<ApiResult<DescribeElasticsearchDomainConfigResponse, DescribeElasticsearchDomainConfigError>> DescribeElasticsearchDomainConfigAsResult(DescribeElasticsearchDomainConfigRequest request,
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
            DescribeElasticsearchDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDomainConfigResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDomainConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<UpdateDomainConfigResponse> UpdateDomainConfig(UpdateDomainConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainConfigResponse>(),
            UpdateDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDomainConfigResponse"/> of <see cref="UpdateDomainConfigError"/> instance.</returns>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Amazon OpenSearch Service domain.
    /// </remarks>
    public Task<ApiResult<UpdateDomainConfigResponse, UpdateDomainConfigError>> UpdateDomainConfigAsResult(UpdateDomainConfigRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/opensearch/domain/{DomainName}/config"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDomainConfigResponse>(),
            UpdateDomainConfigError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateElasticsearchDomainConfigError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.
    /// </remarks>
    public Task<UpdateElasticsearchDomainConfigResponse> UpdateElasticsearchDomainConfig(UpdateElasticsearchDomainConfigRequest request,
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
            UpdateElasticsearchDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Elasticsearch Domain Config
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateElasticsearchDomainConfigResponse"/> of <see cref="UpdateElasticsearchDomainConfigError"/> instance.</returns>
    /// <remarks>
    /// Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.
    /// </remarks>
    public Task<ApiResult<UpdateElasticsearchDomainConfigResponse, UpdateElasticsearchDomainConfigError>> UpdateElasticsearchDomainConfigAsResult(UpdateElasticsearchDomainConfigRequest request,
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
            UpdateElasticsearchDomainConfigError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
