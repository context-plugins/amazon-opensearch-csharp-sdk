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
using AmazonOpensearch.Requests.DataSourceApi;

namespace AmazonOpensearch.Api;

public sealed class DataSourceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataSourceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AddDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new direct-query data source to the specified domain. For more information, see Creating Amazon OpenSearch Service data source integrations with Amazon S3.
    /// </remarks>
    public Task<AddDataSourceResponse> AddDataSource(AddDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddDataSourceResponse>(),
            AddDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AddDataSourceResponse"/> of <see cref="AddDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Creates a new direct-query data source to the specified domain. For more information, see Creating Amazon OpenSearch Service data source integrations with Amazon S3.
    /// </remarks>
    public Task<ApiResult<AddDataSourceResponse, AddDataSourceError>> AddDataSourceAsResult(AddDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AddDataSourceResponse>(),
            AddDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a direct-query data source. For more information, see Deleting an Amazon OpenSearch Service data source with Amazon S3.
    /// </remarks>
    public Task<DeleteDataSourceResponse> DeleteDataSource(DeleteDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataSourceResponse>(),
            DeleteDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDataSourceResponse"/> of <see cref="DeleteDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Deletes a direct-query data source. For more information, see Deleting an Amazon OpenSearch Service data source with Amazon S3.
    /// </remarks>
    public Task<ApiResult<DeleteDataSourceResponse, DeleteDataSourceError>> DeleteDataSourceAsResult(DeleteDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDataSourceResponse>(),
            DeleteDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a direct query data source.
    /// </remarks>
    public Task<GetDataSourceResponse> GetDataSource(GetDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSourceResponse>(),
            GetDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDataSourceResponse"/> of <see cref="GetDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a direct query data source.
    /// </remarks>
    public Task<ApiResult<GetDataSourceResponse, GetDataSourceError>> GetDataSourceAsResult(GetDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSourceResponse>(),
            GetDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSourcesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSourcesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists direct-query data sources for a specific domain. For more information, see For more information, see Working with Amazon OpenSearch Service direct queries with Amazon S3.
    /// </remarks>
    public Task<ListDataSourcesResponse> ListDataSources(ListDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSourcesResponse>(),
            ListDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sources
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSourcesResponse"/> of <see cref="ListDataSourcesError"/> instance.</returns>
    /// <remarks>
    /// Lists direct-query data sources for a specific domain. For more information, see For more information, see Working with Amazon OpenSearch Service direct queries with Amazon S3.
    /// </remarks>
    public Task<ApiResult<ListDataSourcesResponse, ListDataSourcesError>> ListDataSourcesAsResult(ListDataSourcesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource"),
            [new TemplateParam("DomainName", request.DomainName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSourcesResponse>(),
            ListDataSourcesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a direct-query data source. For more information, see Working with Amazon OpenSearch Service data source integrations with Amazon S3.
    /// </remarks>
    public Task<UpdateDataSourceResponse> UpdateDataSource(UpdateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSourceResponse>(),
            UpdateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDataSourceResponse"/> of <see cref="UpdateDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Updates a direct-query data source. For more information, see Working with Amazon OpenSearch Service data source integrations with Amazon S3.
    /// </remarks>
    public Task<ApiResult<UpdateDataSourceResponse, UpdateDataSourceError>> UpdateDataSourceAsResult(UpdateDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/opensearch/domain/{DomainName}/dataSource/{Name}"),
            [new TemplateParam("DomainName", request.DomainName), new TemplateParam("Name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSourceResponse>(),
            UpdateDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
