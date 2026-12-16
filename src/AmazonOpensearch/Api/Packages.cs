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
using AmazonOpensearch.Requests.Packages;

namespace AmazonOpensearch.Api;

public sealed class Packages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Packages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociatePackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a package with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<AssociatePackageResponse> AssociatePackage(AssociatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/packages/associate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociatePackageResponse>(),
            AssociatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociatePackageResponse"/> of <see cref="AssociatePackageError"/> instance.</returns>
    /// <remarks>
    /// Associates a package with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<AssociatePackageResponse, AssociatePackageError>> AssociatePackageAsResult(AssociatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/packages/associate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociatePackageResponse>(),
            AssociatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociatePackageAmazonOpenSearchServicePackagesApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a package with an Amazon ES domain.
    /// </remarks>
    public Task<AssociatePackageResponse> AssociatePackageAmazonOpenSearchServicePackagesApi(AssociatePackageAmazonOpenSearchServicePackagesApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/packages/associate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AssociatePackageResponse>(),
            AssociatePackageAmazonOpenSearchServicePackagesApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociatePackageResponse"/> of <see cref="AssociatePackageAmazonOpenSearchServicePackagesApiError"/> instance.</returns>
    /// <remarks>
    /// Associates a package with an Amazon ES domain.
    /// </remarks>
    public Task<ApiResult<AssociatePackageResponse, AssociatePackageAmazonOpenSearchServicePackagesApiError>> AssociatePackageAmazonOpenSearchServicePackagesApiAsResult(AssociatePackageAmazonOpenSearchServicePackagesApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/packages/associate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AssociatePackageResponse>(),
            AssociatePackageAmazonOpenSearchServicePackagesApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AssociatePackagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociatePackagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Operation in the Amazon OpenSearch Service API for associating multiple packages with a domain simultaneously.
    /// </remarks>
    public Task<AssociatePackagesResponse> AssociatePackages(AssociatePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/associateMultiple"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociatePackagesResponse>(),
            AssociatePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AssociatePackagesResponse"/> of <see cref="AssociatePackagesError"/> instance.</returns>
    /// <remarks>
    /// Operation in the Amazon OpenSearch Service API for associating multiple packages with a domain simultaneously.
    /// </remarks>
    public Task<ApiResult<AssociatePackagesResponse, AssociatePackagesError>> AssociatePackagesAsResult(AssociatePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/associateMultiple"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AssociatePackagesResponse>(),
            AssociatePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<CreatePackageResponse> CreatePackage(CreatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageResponse>(),
            CreatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePackageResponse"/> of <see cref="CreatePackageError"/> instance.</returns>
    /// <remarks>
    /// Creates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<CreatePackageResponse, CreatePackageError>> CreatePackageAsResult(CreatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageResponse>(),
            CreatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePackage1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a package for use with Amazon ES domains.
    /// </remarks>
    public Task<CreatePackageResponse> CreatePackage1(CreatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageResponse>(),
            CreatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreatePackageResponse"/> of <see cref="CreatePackage1Error"/> instance.</returns>
    /// <remarks>
    /// Create a package for use with Amazon ES domains.
    /// </remarks>
    public Task<ApiResult<CreatePackageResponse, CreatePackage1Error>> CreatePackage1AsResult(CreatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePackageResponse>(),
            CreatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DeletePackageResponse> DeletePackage(DeletePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}"),
            [new TemplateParam("PackageID", request.PackageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePackageResponse>(),
            DeletePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeletePackageResponse"/> of <see cref="DeletePackageError"/> instance.</returns>
    /// <remarks>
    /// Deletes an Amazon OpenSearch Service package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DeletePackageResponse, DeletePackageError>> DeletePackageAsResult(DeletePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}"),
            [new TemplateParam("PackageID", request.PackageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePackageResponse>(),
            DeletePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeletePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePackage1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the package.
    /// </remarks>
    public Task<DeletePackageResponse> DeletePackage1(DeletePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}"),
            [new TemplateParam("PackageID", request.PackageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePackageResponse>(),
            DeletePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeletePackageResponse"/> of <see cref="DeletePackage1Error"/> instance.</returns>
    /// <remarks>
    /// Delete the package.
    /// </remarks>
    public Task<ApiResult<DeletePackageResponse, DeletePackage1Error>> DeletePackage1AsResult(DeletePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}"),
            [new TemplateParam("PackageID", request.PackageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeletePackageResponse>(),
            DeletePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribePackagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePackagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes all packages available to OpenSearch Service. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DescribePackagesResponse> DescribePackages(DescribePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribePackagesResponse>(),
            DescribePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribePackagesResponse"/> of <see cref="DescribePackagesError"/> instance.</returns>
    /// <remarks>
    /// Describes all packages available to OpenSearch Service. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DescribePackagesResponse, DescribePackagesError>> DescribePackagesAsResult(DescribePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DescribePackagesResponse>(),
            DescribePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsDescribePackagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribePackages1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes all packages available to Amazon ES. Includes options for filtering, limiting the number of results, and pagination.
    /// </remarks>
    public Task<EsDescribePackagesResponse> DescribePackages1(DescribePackages1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EsDescribePackagesResponse>(),
            DescribePackages1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsDescribePackagesResponse"/> of <see cref="DescribePackages1Error"/> instance.</returns>
    /// <remarks>
    /// Describes all packages available to Amazon ES. Includes options for filtering, limiting the number of results, and pagination.
    /// </remarks>
    public Task<ApiResult<EsDescribePackagesResponse, DescribePackages1Error>> DescribePackages1AsResult(DescribePackages1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EsDescribePackagesResponse>(),
            DescribePackages1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DissociatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DissociatePackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a package from the specified Amazon OpenSearch Service domain. The package can't be in use with any OpenSearch index for the dissociation to succeed. The package is still available in OpenSearch Service for association later. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<DissociatePackageResponse> DissociatePackage(DissociatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/packages/dissociate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DissociatePackageResponse>(),
            DissociatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DissociatePackageResponse"/> of <see cref="DissociatePackageError"/> instance.</returns>
    /// <remarks>
    /// Removes a package from the specified Amazon OpenSearch Service domain. The package can't be in use with any OpenSearch index for the dissociation to succeed. The package is still available in OpenSearch Service for association later. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<DissociatePackageResponse, DissociatePackageError>> DissociatePackageAsResult(DissociatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2021-01-01/packages/dissociate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DissociatePackageResponse>(),
            DissociatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DissociatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DissociatePackage1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Dissociates a package from the Amazon ES domain.
    /// </remarks>
    public Task<DissociatePackageResponse> DissociatePackage1(DissociatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/packages/dissociate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DissociatePackageResponse>(),
            DissociatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DissociatePackageResponse"/> of <see cref="DissociatePackage1Error"/> instance.</returns>
    /// <remarks>
    /// Dissociates a package from the Amazon ES domain.
    /// </remarks>
    public Task<ApiResult<DissociatePackageResponse, DissociatePackage1Error>> DissociatePackage1AsResult(DissociatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi(
                "/2015-01-01/packages/dissociate/{PackageID}/{DomainName}"),
            [new TemplateParam("PackageID", request.PackageId), new TemplateParam("DomainName", request.DomainName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DissociatePackageResponse>(),
            DissociatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DissociatePackagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DissociatePackagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Dissociates multiple packages from a domain simultaneously.
    /// </remarks>
    public Task<DissociatePackagesResponse> DissociatePackages(DissociatePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/dissociateMultiple"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DissociatePackagesResponse>(),
            DissociatePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate Packages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DissociatePackagesResponse"/> of <see cref="DissociatePackagesError"/> instance.</returns>
    /// <remarks>
    /// Dissociates multiple packages from a domain simultaneously.
    /// </remarks>
    public Task<ApiResult<DissociatePackagesResponse, DissociatePackagesError>> DissociatePackagesAsResult(DissociatePackagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/dissociateMultiple"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DissociatePackagesResponse>(),
            DissociatePackagesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EsGetPackageVersionHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPackageVersionHistory12Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of versions of the package, along with their creation time and commit message.
    /// </remarks>
    public Task<EsGetPackageVersionHistoryResponse> GetPackageVersionHistory12(GetPackageVersionHistory12Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}/history"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetPackageVersionHistoryResponse>(),
            GetPackageVersionHistory12Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsGetPackageVersionHistoryResponse"/> of <see cref="GetPackageVersionHistory12Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of versions of the package, along with their creation time and commit message.
    /// </remarks>
    public Task<ApiResult<EsGetPackageVersionHistoryResponse, GetPackageVersionHistory12Error>> GetPackageVersionHistory12AsResult(GetPackageVersionHistory12Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/{PackageID}/history"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EsGetPackageVersionHistoryResponse>(),
            GetPackageVersionHistory12Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPackageVersionHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPackageVersionHistory2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of Amazon OpenSearch Service package versions, along with their creation time, commit message, and plugin properties (if the package is a zip plugin package). For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<GetPackageVersionHistoryResponse> GetPackageVersionHistory2(GetPackageVersionHistory2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}/history"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageVersionHistoryResponse>(),
            GetPackageVersionHistory2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Package Version History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetPackageVersionHistoryResponse"/> of <see cref="GetPackageVersionHistory2Error"/> instance.</returns>
    /// <remarks>
    /// Returns a list of Amazon OpenSearch Service package versions, along with their creation time, commit message, and plugin properties (if the package is a zip plugin package). For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<GetPackageVersionHistoryResponse, GetPackageVersionHistory2Error>> GetPackageVersionHistory2AsResult(GetPackageVersionHistory2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/{PackageID}/history"),
            [new TemplateParam("PackageID", request.PackageId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPackageVersionHistoryResponse>(),
            GetPackageVersionHistory2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainsForPackage12Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon ES domains associated with the package.
    /// </remarks>
    public Task<EsListDomainsForPackageResponse> ListDomainsForPackage12(ListDomainsForPackage12Request request,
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
            ListDomainsForPackage12Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListDomainsForPackageResponse"/> of <see cref="ListDomainsForPackage12Error"/> instance.</returns>
    /// <remarks>
    /// Lists all Amazon ES domains associated with the package.
    /// </remarks>
    public Task<ApiResult<EsListDomainsForPackageResponse, ListDomainsForPackage12Error>> ListDomainsForPackage12AsResult(ListDomainsForPackage12Request request,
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
            ListDomainsForPackage12Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListDomainsForPackage2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ListDomainsForPackageResponse> ListDomainsForPackage2(ListDomainsForPackage2Request request,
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
            ListDomainsForPackage2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Domains For Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDomainsForPackageResponse"/> of <see cref="ListDomainsForPackage2Error"/> instance.</returns>
    /// <remarks>
    /// Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<ListDomainsForPackageResponse, ListDomainsForPackage2Error>> ListDomainsForPackage2AsResult(ListDomainsForPackage2Request request,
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
            ListDomainsForPackage2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListPackagesForDomain12Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all packages associated with the Amazon ES domain.
    /// </remarks>
    public Task<EsListPackagesForDomainResponse> ListPackagesForDomain12(ListPackagesForDomain12Request request,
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
            ListPackagesForDomain12Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EsListPackagesForDomainResponse"/> of <see cref="ListPackagesForDomain12Error"/> instance.</returns>
    /// <remarks>
    /// Lists all packages associated with the Amazon ES domain.
    /// </remarks>
    public Task<ApiResult<EsListPackagesForDomainResponse, ListPackagesForDomain12Error>> ListPackagesForDomain12AsResult(ListPackagesForDomain12Request request,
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
            ListPackagesForDomain12Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListPackagesForDomain2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ListPackagesForDomainResponse> ListPackagesForDomain2(ListPackagesForDomain2Request request,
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
            ListPackagesForDomain2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Packages For Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListPackagesForDomainResponse"/> of <see cref="ListPackagesForDomain2Error"/> instance.</returns>
    /// <remarks>
    /// Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<ListPackagesForDomainResponse, ListPackagesForDomain2Error>> ListPackagesForDomain2AsResult(ListPackagesForDomain2Request request,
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
            ListPackagesForDomain2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePackageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<UpdatePackageResponse> UpdatePackage(UpdatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageResponse>(),
            UpdatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdatePackageResponse"/> of <see cref="UpdatePackageError"/> instance.</returns>
    /// <remarks>
    /// Updates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.
    /// </remarks>
    public Task<ApiResult<UpdatePackageResponse, UpdatePackageError>> UpdatePackageAsResult(UpdatePackageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageResponse>(),
            UpdatePackageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePackageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePackage1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a package for use with Amazon ES domains.
    /// </remarks>
    public Task<UpdatePackageResponse> UpdatePackage1(UpdatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageResponse>(),
            UpdatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdatePackageResponse"/> of <see cref="UpdatePackage1Error"/> instance.</returns>
    /// <remarks>
    /// Updates a package for use with Amazon ES domains.
    /// </remarks>
    public Task<ApiResult<UpdatePackageResponse, UpdatePackage1Error>> UpdatePackage1AsResult(UpdatePackage1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2015-01-01/packages/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageResponse>(),
            UpdatePackage1Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Scope
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePackageScopeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePackageScopeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the scope of a package. Scope of the package defines users who can view and associate a package.
    /// </remarks>
    public Task<UpdatePackageScopeResponse> UpdatePackageScope(UpdatePackageScopeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/updateScope"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageScopeResponse>(),
            UpdatePackageScopeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Package Scope
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdatePackageScopeResponse"/> of <see cref="UpdatePackageScopeError"/> instance.</returns>
    /// <remarks>
    /// Updates the scope of a package. Scope of the package defines users who can view and associate a package.
    /// </remarks>
    public Task<ApiResult<UpdatePackageScopeResponse, UpdatePackageScopeError>> UpdatePackageScopeAsResult(UpdatePackageScopeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonOpenSearchServiceCapabilityApi("/2021-01-01/packages/updateScope"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePackageScopeResponse>(),
            UpdatePackageScopeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
