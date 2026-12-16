<!-- Generated file — do not edit; regenerated with the SDK. -->

# OpenSearch — operations

Accessor: `client.OpenSearch` · Source: `src/AmazonOpensearch/Api/OpenSearch.cs` · 44 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddDirectQueryDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddDirectQueryDataSource(AddDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AddDirectQueryDataSourceResponse`
- **Result**: `Task<ApiResult<AddDirectQueryDataSourceResponse, AddDirectQueryDataSourceError>> AddDirectQueryDataSourceAsResult(AddDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddDirectQueryDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddDirectQueryDataSourceRequest` | `src/AmazonOpensearch/Requests/OpenSearch/AddDirectQueryDataSourceRequest.cs` |
| `OpensearchDirectQueryDataSource202111Request` | `src/AmazonOpensearch/Models/OpensearchDirectQueryDataSource202111Request.cs` |
| `AddDirectQueryDataSourceResponse` | `src/AmazonOpensearch/Models/AddDirectQueryDataSourceResponse.cs` |
| `AddDirectQueryDataSourceError` | `src/AmazonOpensearch/Errors/AddDirectQueryDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CancelServiceSoftwareUpdate

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelServiceSoftwareUpdate(CancelServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CancelServiceSoftwareUpdateResponse`
- **Result**: `Task<ApiResult<CancelServiceSoftwareUpdateResponse, CancelServiceSoftwareUpdateError>> CancelServiceSoftwareUpdateAsResult(CancelServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelServiceSoftwareUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelServiceSoftwareUpdateRequest` | `src/AmazonOpensearch/Requests/OpenSearch/CancelServiceSoftwareUpdateRequest.cs` |
| `OpensearchServiceSoftwareUpdateCancel202111Request` | `src/AmazonOpensearch/Models/OpensearchServiceSoftwareUpdateCancel202111Request.cs` |
| `CancelServiceSoftwareUpdateResponse` | `src/AmazonOpensearch/Models/CancelServiceSoftwareUpdateResponse.cs` |
| `CancelServiceSoftwareUpdateError` | `src/AmazonOpensearch/Errors/CancelServiceSoftwareUpdateError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CompareDomainConfiguration

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CompareDomainConfiguration(CompareDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CompareDomainConfigurationResponse`
- **Result**: `Task<ApiResult<CompareDomainConfigurationResponse, CompareDomainConfigurationError>> CompareDomainConfigurationAsResult(CompareDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompareDomainConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareDomainConfigurationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/CompareDomainConfigurationRequest.cs` |
| `OpensearchCompareDomainConfiguration202111Request` | `src/AmazonOpensearch/Models/OpensearchCompareDomainConfiguration202111Request.cs` |
| `CompareDomainConfigurationResponse` | `src/AmazonOpensearch/Models/CompareDomainConfigurationResponse.cs` |
| `CompareDomainConfigurationError` | `src/AmazonOpensearch/Errors/CompareDomainConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateApplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApplicationResponse`
- **Result**: `Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/CreateApplicationRequest.cs` |
| `OpensearchApplication202111Request` | `src/AmazonOpensearch/Models/OpensearchApplication202111Request.cs` |
| `CreateApplicationResponse` | `src/AmazonOpensearch/Models/CreateApplicationResponse.cs` |
| `CreateApplicationError` | `src/AmazonOpensearch/Errors/CreateApplicationError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomain(CreateDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDomainResponse`
- **Result**: `Task<ApiResult<CreateDomainResponse, CreateDomainError>> CreateDomainAsResult(CreateDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainRequest` | `src/AmazonOpensearch/Requests/OpenSearch/CreateDomainRequest.cs` |
| `OpensearchDomain202111Request` | `src/AmazonOpensearch/Models/OpensearchDomain202111Request.cs` |
| `CreateDomainResponse` | `src/AmazonOpensearch/Models/CreateDomainResponse.cs` |
| `CreateDomainError` | `src/AmazonOpensearch/Errors/CreateDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateOutboundConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateOutboundConnection(CreateOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateOutboundConnectionResponse`
- **Result**: `Task<ApiResult<CreateOutboundConnectionResponse, CreateOutboundConnectionError>> CreateOutboundConnectionAsResult(CreateOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOutboundConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOutboundConnectionRequest` | `src/AmazonOpensearch/Requests/OpenSearch/CreateOutboundConnectionRequest.cs` |
| `OpensearchCcOutboundConnection202111Request` | `src/AmazonOpensearch/Models/OpensearchCcOutboundConnection202111Request.cs` |
| `CreateOutboundConnectionResponse` | `src/AmazonOpensearch/Models/CreateOutboundConnectionResponse.cs` |
| `CreateOutboundConnectionError` | `src/AmazonOpensearch/Errors/CreateOutboundConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateVpcEndpoint2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEndpoint2(CreateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVpcEndpointResponse`
- **Result**: `Task<ApiResult<CreateVpcEndpointResponse, CreateVpcEndpoint2Error>> CreateVpcEndpoint2AsResult(CreateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVpcEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcEndpoint2Request` | `src/AmazonOpensearch/Requests/OpenSearch/CreateVpcEndpoint2Request.cs` |
| `OpensearchVpcEndpoints202111Request` | `src/AmazonOpensearch/Models/OpensearchVpcEndpoints202111Request.cs` |
| `CreateVpcEndpointResponse` | `src/AmazonOpensearch/Models/CreateVpcEndpointResponse.cs` |
| `CreateVpcEndpoint2Error` | `src/AmazonOpensearch/Errors/CreateVpcEndpoint2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteApplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonOpensearch/Errors/DeleteApplicationError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteDirectQueryDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDirectQueryDataSource(DeleteDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSourceName`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteDirectQueryDataSourceError>> DeleteDirectQueryDataSourceAsResult(DeleteDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDirectQueryDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDirectQueryDataSourceRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteDirectQueryDataSourceRequest.cs` |
| `DeleteDirectQueryDataSourceError` | `src/AmazonOpensearch/Errors/DeleteDirectQueryDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomain(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteDomainResponse`
- **Result**: `Task<ApiResult<DeleteDomainResponse, DeleteDomainError>> DeleteDomainAsResult(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteDomainRequest.cs` |
| `DeleteDomainResponse` | `src/AmazonOpensearch/Models/DeleteDomainResponse.cs` |
| `DeleteDomainError` | `src/AmazonOpensearch/Errors/DeleteDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteInboundConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInboundConnection(DeleteInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectionId`
- **Returns**: `DeleteInboundConnectionResponse`
- **Result**: `Task<ApiResult<DeleteInboundConnectionResponse, DeleteInboundConnectionError>> DeleteInboundConnectionAsResult(DeleteInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInboundConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInboundConnectionRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteInboundConnectionRequest.cs` |
| `DeleteInboundConnectionResponse` | `src/AmazonOpensearch/Models/DeleteInboundConnectionResponse.cs` |
| `DeleteInboundConnectionError` | `src/AmazonOpensearch/Errors/DeleteInboundConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DeleteOutboundConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOutboundConnection(DeleteOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectionId`
- **Returns**: `DeleteOutboundConnectionResponse`
- **Result**: `Task<ApiResult<DeleteOutboundConnectionResponse, DeleteOutboundConnectionError>> DeleteOutboundConnectionAsResult(DeleteOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteOutboundConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOutboundConnectionRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteOutboundConnectionRequest.cs` |
| `DeleteOutboundConnectionResponse` | `src/AmazonOpensearch/Models/DeleteOutboundConnectionResponse.cs` |
| `DeleteOutboundConnectionError` | `src/AmazonOpensearch/Errors/DeleteOutboundConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DeleteVpcEndpoint2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEndpoint2(DeleteVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VpcEndpointId`
- **Returns**: `DeleteVpcEndpointResponse`
- **Result**: `Task<ApiResult<DeleteVpcEndpointResponse, DeleteVpcEndpoint2Error>> DeleteVpcEndpoint2AsResult(DeleteVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVpcEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVpcEndpoint2Request` | `src/AmazonOpensearch/Requests/OpenSearch/DeleteVpcEndpoint2Request.cs` |
| `DeleteVpcEndpointResponse` | `src/AmazonOpensearch/Models/DeleteVpcEndpointResponse.cs` |
| `DeleteVpcEndpoint2Error` | `src/AmazonOpensearch/Errors/DeleteVpcEndpoint2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomain(DescribeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeDomainResponse`
- **Result**: `Task<ApiResult<DescribeDomainResponse, DescribeDomainError>> DescribeDomainAsResult(DescribeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeDomainRequest.cs` |
| `DescribeDomainResponse` | `src/AmazonOpensearch/Models/DescribeDomainResponse.cs` |
| `DescribeDomainError` | `src/AmazonOpensearch/Errors/DescribeDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomains

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomains(DescribeDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeDomainsResponse`
- **Result**: `Task<ApiResult<DescribeDomainsResponse, DescribeDomainsError>> DescribeDomainsAsResult(DescribeDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeDomainsRequest.cs` |
| `OpensearchDomainInfo202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainInfo202111Request.cs` |
| `DescribeDomainsResponse` | `src/AmazonOpensearch/Models/DescribeDomainsResponse.cs` |
| `DescribeDomainsError` | `src/AmazonOpensearch/Errors/DescribeDomainsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeInboundConnections

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInboundConnections(DescribeInboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeInboundConnectionsResponse`
- **Result**: `Task<ApiResult<DescribeInboundConnectionsResponse, DescribeInboundConnectionsError>> DescribeInboundConnectionsAsResult(DescribeInboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInboundConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPaginationTokenException([NotNullWhen(true)] out InvalidPaginationTokenException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInboundConnectionsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeInboundConnectionsRequest.cs` |
| `OpensearchCcInboundConnectionSearch202111Request` | `src/AmazonOpensearch/Models/OpensearchCcInboundConnectionSearch202111Request.cs` |
| `DescribeInboundConnectionsResponse` | `src/AmazonOpensearch/Models/DescribeInboundConnectionsResponse.cs` |
| `DescribeInboundConnectionsError` | `src/AmazonOpensearch/Errors/DescribeInboundConnectionsError.cs` |
| `InvalidPaginationTokenException` | `src/AmazonOpensearch/Models/InvalidPaginationTokenException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DescribeInsightDetails

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInsightDetails(DescribeInsightDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeInsightDetailsResponse`
- **Result**: `Task<ApiResult<DescribeInsightDetailsResponse, DescribeInsightDetailsError>> DescribeInsightDetailsAsResult(DescribeInsightDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInsightDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInsightDetailsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeInsightDetailsRequest.cs` |
| `OpensearchInsightDetails202111Request` | `src/AmazonOpensearch/Models/OpensearchInsightDetails202111Request.cs` |
| `DescribeInsightDetailsResponse` | `src/AmazonOpensearch/Models/DescribeInsightDetailsResponse.cs` |
| `DescribeInsightDetailsError` | `src/AmazonOpensearch/Errors/DescribeInsightDetailsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeInstanceTypeLimits

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceTypeLimits(DescribeInstanceTypeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceType`, `EngineVersion`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`
- **Returns**: `DescribeInstanceTypeLimitsResponse`
- **Result**: `Task<ApiResult<DescribeInstanceTypeLimitsResponse, DescribeInstanceTypeLimitsError>> DescribeInstanceTypeLimitsAsResult(DescribeInstanceTypeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInstanceTypeLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInstanceTypeLimitsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeInstanceTypeLimitsRequest.cs` |
| `InstanceTypeDescribeInstanceTypeLimits` | `src/AmazonOpensearch/Models/Enums/InstanceTypeDescribeInstanceTypeLimits.cs` |
| `DescribeInstanceTypeLimitsResponse` | `src/AmazonOpensearch/Models/DescribeInstanceTypeLimitsResponse.cs` |
| `DescribeInstanceTypeLimitsError` | `src/AmazonOpensearch/Errors/DescribeInstanceTypeLimitsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeOutboundConnections

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOutboundConnections(DescribeOutboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOutboundConnectionsResponse`
- **Result**: `Task<ApiResult<DescribeOutboundConnectionsResponse, DescribeOutboundConnectionsError>> DescribeOutboundConnectionsAsResult(DescribeOutboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeOutboundConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPaginationTokenException([NotNullWhen(true)] out InvalidPaginationTokenException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOutboundConnectionsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeOutboundConnectionsRequest.cs` |
| `OpensearchCcOutboundConnectionSearch202111Request` | `src/AmazonOpensearch/Models/OpensearchCcOutboundConnectionSearch202111Request.cs` |
| `DescribeOutboundConnectionsResponse` | `src/AmazonOpensearch/Models/DescribeOutboundConnectionsResponse.cs` |
| `DescribeOutboundConnectionsError` | `src/AmazonOpensearch/Errors/DescribeOutboundConnectionsError.cs` |
| `InvalidPaginationTokenException` | `src/AmazonOpensearch/Models/InvalidPaginationTokenException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DescribeReservedInstanceOfferings

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedInstanceOfferings(DescribeReservedInstanceOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `offeringId` ← `OfferingId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeReservedInstanceOfferingsResponse`
- **Result**: `Task<ApiResult<DescribeReservedInstanceOfferingsResponse, DescribeReservedInstanceOfferingsError>> DescribeReservedInstanceOfferingsAsResult(DescribeReservedInstanceOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReservedInstanceOfferingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedInstanceOfferingsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeReservedInstanceOfferingsRequest.cs` |
| `DescribeReservedInstanceOfferingsResponse` | `src/AmazonOpensearch/Models/DescribeReservedInstanceOfferingsResponse.cs` |
| `DescribeReservedInstanceOfferingsError` | `src/AmazonOpensearch/Errors/DescribeReservedInstanceOfferingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeReservedInstances

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedInstances(DescribeReservedInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `reservationId` ← `ReservationId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeReservedInstancesResponse`
- **Result**: `Task<ApiResult<DescribeReservedInstancesResponse, DescribeReservedInstancesError>> DescribeReservedInstancesAsResult(DescribeReservedInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReservedInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedInstancesRequest` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeReservedInstancesRequest.cs` |
| `DescribeReservedInstancesResponse` | `src/AmazonOpensearch/Models/DescribeReservedInstancesResponse.cs` |
| `DescribeReservedInstancesError` | `src/AmazonOpensearch/Errors/DescribeReservedInstancesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeVpcEndpoints2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpoints2(DescribeVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeVpcEndpointsResponse`
- **Result**: `Task<ApiResult<DescribeVpcEndpointsResponse, DescribeVpcEndpoints2Error>> DescribeVpcEndpoints2AsResult(DescribeVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVpcEndpoints2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVpcEndpoints2Request` | `src/AmazonOpensearch/Requests/OpenSearch/DescribeVpcEndpoints2Request.cs` |
| `OpensearchVpcEndpointsDescribe202111Request` | `src/AmazonOpensearch/Models/OpensearchVpcEndpointsDescribe202111Request.cs` |
| `DescribeVpcEndpointsResponse` | `src/AmazonOpensearch/Models/DescribeVpcEndpointsResponse.cs` |
| `DescribeVpcEndpoints2Error` | `src/AmazonOpensearch/Errors/DescribeVpcEndpoints2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetApplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetApplicationResponse`
- **Result**: `Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/GetApplicationRequest.cs` |
| `GetApplicationResponse` | `src/AmazonOpensearch/Models/GetApplicationResponse.cs` |
| `GetApplicationError` | `src/AmazonOpensearch/Errors/GetApplicationError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetCompatibleVersions

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCompatibleVersions(GetCompatibleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`
- **Returns**: `GetCompatibleVersionsResponse`
- **Result**: `Task<ApiResult<GetCompatibleVersionsResponse, GetCompatibleVersionsError>> GetCompatibleVersionsAsResult(GetCompatibleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCompatibleVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCompatibleVersionsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/GetCompatibleVersionsRequest.cs` |
| `GetCompatibleVersionsResponse` | `src/AmazonOpensearch/Models/GetCompatibleVersionsResponse.cs` |
| `GetCompatibleVersionsError` | `src/AmazonOpensearch/Errors/GetCompatibleVersionsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetDefaultApplicationSetting

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDefaultApplicationSetting(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDefaultApplicationSettingResponse`
- **Result**: `Task<ApiResult<GetDefaultApplicationSettingResponse, GetDefaultApplicationSettingError>> GetDefaultApplicationSettingAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDefaultApplicationSettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDefaultApplicationSettingResponse` | `src/AmazonOpensearch/Models/GetDefaultApplicationSettingResponse.cs` |
| `GetDefaultApplicationSettingError` | `src/AmazonOpensearch/Errors/GetDefaultApplicationSettingError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetDirectQueryDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDirectQueryDataSource(GetDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSourceName`
- **Returns**: `GetDirectQueryDataSourceResponse`
- **Result**: `Task<ApiResult<GetDirectQueryDataSourceResponse, GetDirectQueryDataSourceError>> GetDirectQueryDataSourceAsResult(GetDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDirectQueryDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDirectQueryDataSourceRequest` | `src/AmazonOpensearch/Requests/OpenSearch/GetDirectQueryDataSourceRequest.cs` |
| `GetDirectQueryDataSourceResponse` | `src/AmazonOpensearch/Models/GetDirectQueryDataSourceResponse.cs` |
| `GetDirectQueryDataSourceError` | `src/AmazonOpensearch/Errors/GetDirectQueryDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetMigration

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMigration(GetMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MigrationId`
- **Returns**: `GetMigrationResponse`
- **Result**: `Task<ApiResult<GetMigrationResponse, GetMigrationError>> GetMigrationAsResult(GetMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMigrationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/GetMigrationRequest.cs` |
| `GetMigrationResponse` | `src/AmazonOpensearch/Models/GetMigrationResponse.cs` |
| `GetMigrationError` | `src/AmazonOpensearch/Errors/GetMigrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### InsightFeedback

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `InsightFeedback(InsightFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InsightFeedbackResponse`
- **Result**: `Task<ApiResult<InsightFeedbackResponse, InsightFeedbackError>> InsightFeedbackAsResult(InsightFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InsightFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InsightFeedbackRequest` | `src/AmazonOpensearch/Requests/OpenSearch/InsightFeedbackRequest.cs` |
| `OpensearchInsightFeedback202111Request` | `src/AmazonOpensearch/Models/OpensearchInsightFeedback202111Request.cs` |
| `InsightFeedbackResponse` | `src/AmazonOpensearch/Models/InsightFeedbackResponse.cs` |
| `InsightFeedbackError` | `src/AmazonOpensearch/Errors/InsightFeedbackError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListApplications

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `statuses` ← `Statuses`, `maxResults` ← `MaxResults`
- **Returns**: `ListApplicationsResponse`
- **Result**: `Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListApplicationsRequest.cs` |
| `StatusListApplications` | `src/AmazonOpensearch/Models/Enums/StatusListApplications.cs` |
| `ListApplicationsResponse` | `src/AmazonOpensearch/Models/ListApplicationsResponse.cs` |
| `ListApplicationsError` | `src/AmazonOpensearch/Errors/ListApplicationsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDirectQueryDataSources

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDirectQueryDataSources(ListDirectQueryDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nexttoken` ← `Nexttoken`
- **Returns**: `ListDirectQueryDataSourcesResponse`
- **Result**: `Task<ApiResult<ListDirectQueryDataSourcesResponse, ListDirectQueryDataSourcesError>> ListDirectQueryDataSourcesAsResult(ListDirectQueryDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDirectQueryDataSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDirectQueryDataSourcesRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListDirectQueryDataSourcesRequest.cs` |
| `ListDirectQueryDataSourcesResponse` | `src/AmazonOpensearch/Models/ListDirectQueryDataSourcesResponse.cs` |
| `ListDirectQueryDataSourcesError` | `src/AmazonOpensearch/Errors/ListDirectQueryDataSourcesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListInsights

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInsights(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListInsightsResponse`
- **Result**: `Task<ApiResult<ListInsightsResponse, ListInsightsError>> ListInsightsAsResult(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInsightsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListInsightsRequest.cs` |
| `OpensearchInsights202111Request` | `src/AmazonOpensearch/Models/OpensearchInsights202111Request.cs` |
| `ListInsightsResponse` | `src/AmazonOpensearch/Models/ListInsightsResponse.cs` |
| `ListInsightsError` | `src/AmazonOpensearch/Errors/ListInsightsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListInstanceTypeDetails

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceTypeDetails(ListInstanceTypeDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EngineVersion`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `retrieveAZs` ← `RetrieveAZs`, `instanceType` ← `InstanceType`
- **Returns**: `ListInstanceTypeDetailsResponse`
- **Result**: `Task<ApiResult<ListInstanceTypeDetailsResponse, ListInstanceTypeDetailsError>> ListInstanceTypeDetailsAsResult(ListInstanceTypeDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceTypeDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceTypeDetailsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListInstanceTypeDetailsRequest.cs` |
| `ListInstanceTypeDetailsResponse` | `src/AmazonOpensearch/Models/ListInstanceTypeDetailsResponse.cs` |
| `ListInstanceTypeDetailsError` | `src/AmazonOpensearch/Errors/ListInstanceTypeDetailsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListMigrations

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMigrations(ListMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `applicationId` ← `ApplicationId`, `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListMigrationsResponse`
- **Result**: `Task<ApiResult<ListMigrationsResponse, ListMigrationsError>> ListMigrationsAsResult(ListMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMigrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMigrationsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListMigrationsRequest.cs` |
| `ListMigrationsResponse` | `src/AmazonOpensearch/Models/ListMigrationsResponse.cs` |
| `ListMigrationsError` | `src/AmazonOpensearch/Errors/ListMigrationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVersions

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVersions(ListVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListVersionsResponse`
- **Result**: `Task<ApiResult<ListVersionsResponse, ListVersionsError>> ListVersionsAsResult(ListVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVersionsRequest` | `src/AmazonOpensearch/Requests/OpenSearch/ListVersionsRequest.cs` |
| `ListVersionsResponse` | `src/AmazonOpensearch/Models/ListVersionsResponse.cs` |
| `ListVersionsError` | `src/AmazonOpensearch/Errors/ListVersionsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpoints2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpoints2(ListVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `ListVpcEndpointsResponse`
- **Result**: `Task<ApiResult<ListVpcEndpointsResponse, ListVpcEndpoints2Error>> ListVpcEndpoints2AsResult(ListVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVpcEndpoints2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpoints2Request` | `src/AmazonOpensearch/Requests/OpenSearch/ListVpcEndpoints2Request.cs` |
| `ListVpcEndpointsResponse` | `src/AmazonOpensearch/Models/ListVpcEndpointsResponse.cs` |
| `ListVpcEndpoints2Error` | `src/AmazonOpensearch/Errors/ListVpcEndpoints2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### PurchaseReservedInstanceOffering

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PurchaseReservedInstanceOffering(PurchaseReservedInstanceOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PurchaseReservedInstanceOfferingResponse`
- **Result**: `Task<ApiResult<PurchaseReservedInstanceOfferingResponse, PurchaseReservedInstanceOfferingError>> PurchaseReservedInstanceOfferingAsResult(PurchaseReservedInstanceOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PurchaseReservedInstanceOfferingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PurchaseReservedInstanceOfferingRequest` | `src/AmazonOpensearch/Requests/OpenSearch/PurchaseReservedInstanceOfferingRequest.cs` |
| `OpensearchPurchaseReservedInstanceOffering202111Request` | `src/AmazonOpensearch/Models/OpensearchPurchaseReservedInstanceOffering202111Request.cs` |
| `PurchaseReservedInstanceOfferingResponse` | `src/AmazonOpensearch/Models/PurchaseReservedInstanceOfferingResponse.cs` |
| `PurchaseReservedInstanceOfferingError` | `src/AmazonOpensearch/Errors/PurchaseReservedInstanceOfferingError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### PutDefaultApplicationSetting

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutDefaultApplicationSetting(PutDefaultApplicationSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutDefaultApplicationSettingResponse`
- **Result**: `Task<ApiResult<PutDefaultApplicationSettingResponse, PutDefaultApplicationSettingError>> PutDefaultApplicationSettingAsResult(PutDefaultApplicationSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDefaultApplicationSettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDefaultApplicationSettingRequest` | `src/AmazonOpensearch/Requests/OpenSearch/PutDefaultApplicationSettingRequest.cs` |
| `OpensearchDefaultApplicationSetting202111Request` | `src/AmazonOpensearch/Models/OpensearchDefaultApplicationSetting202111Request.cs` |
| `PutDefaultApplicationSettingResponse` | `src/AmazonOpensearch/Models/PutDefaultApplicationSettingResponse.cs` |
| `PutDefaultApplicationSettingError` | `src/AmazonOpensearch/Errors/PutDefaultApplicationSettingError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RollbackServiceSoftwareUpdate

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RollbackServiceSoftwareUpdate(RollbackServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RollbackServiceSoftwareUpdateResponse`
- **Result**: `Task<ApiResult<RollbackServiceSoftwareUpdateResponse, RollbackServiceSoftwareUpdateError>> RollbackServiceSoftwareUpdateAsResult(RollbackServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RollbackServiceSoftwareUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackServiceSoftwareUpdateRequest` | `src/AmazonOpensearch/Requests/OpenSearch/RollbackServiceSoftwareUpdateRequest.cs` |
| `OpensearchServiceSoftwareUpdateRollback202111Request` | `src/AmazonOpensearch/Models/OpensearchServiceSoftwareUpdateRollback202111Request.cs` |
| `RollbackServiceSoftwareUpdateResponse` | `src/AmazonOpensearch/Models/RollbackServiceSoftwareUpdateResponse.cs` |
| `RollbackServiceSoftwareUpdateError` | `src/AmazonOpensearch/Errors/RollbackServiceSoftwareUpdateError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### StartMigration

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartMigration(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartMigrationResponse`
- **Result**: `Task<ApiResult<StartMigrationResponse, StartMigrationError>> StartMigrationAsResult(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMigrationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/StartMigrationRequest.cs` |
| `OpensearchAppMigrations202111Request` | `src/AmazonOpensearch/Models/OpensearchAppMigrations202111Request.cs` |
| `StartMigrationResponse` | `src/AmazonOpensearch/Models/StartMigrationResponse.cs` |
| `StartMigrationError` | `src/AmazonOpensearch/Errors/StartMigrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### StartServiceSoftwareUpdate

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartServiceSoftwareUpdate(StartServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartServiceSoftwareUpdateResponse`
- **Result**: `Task<ApiResult<StartServiceSoftwareUpdateResponse, StartServiceSoftwareUpdateError>> StartServiceSoftwareUpdateAsResult(StartServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartServiceSoftwareUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartServiceSoftwareUpdateRequest` | `src/AmazonOpensearch/Requests/OpenSearch/StartServiceSoftwareUpdateRequest.cs` |
| `OpensearchServiceSoftwareUpdateStart202111Request` | `src/AmazonOpensearch/Models/OpensearchServiceSoftwareUpdateStart202111Request.cs` |
| `StartServiceSoftwareUpdateResponse` | `src/AmazonOpensearch/Models/StartServiceSoftwareUpdateResponse.cs` |
| `StartServiceSoftwareUpdateError` | `src/AmazonOpensearch/Errors/StartServiceSoftwareUpdateError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateApplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UpdateApplicationResponse`
- **Result**: `Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonOpensearch/Requests/OpenSearch/UpdateApplicationRequest.cs` |
| `OpensearchApplication202111RequestUpdateApplication` | `src/AmazonOpensearch/Models/OpensearchApplication202111RequestUpdateApplication.cs` |
| `UpdateApplicationResponse` | `src/AmazonOpensearch/Models/UpdateApplicationResponse.cs` |
| `UpdateApplicationError` | `src/AmazonOpensearch/Errors/UpdateApplicationError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateDirectQueryDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDirectQueryDataSource(UpdateDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSourceName`
- **Returns**: `UpdateDirectQueryDataSourceResponse`
- **Result**: `Task<ApiResult<UpdateDirectQueryDataSourceResponse, UpdateDirectQueryDataSourceError>> UpdateDirectQueryDataSourceAsResult(UpdateDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDirectQueryDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDirectQueryDataSourceRequest` | `src/AmazonOpensearch/Requests/OpenSearch/UpdateDirectQueryDataSourceRequest.cs` |
| `OpensearchDirectQueryDataSource202111RequestUpdateDirectQueryDataSource` | `src/AmazonOpensearch/Models/OpensearchDirectQueryDataSource202111RequestUpdateDirectQueryDataSource.cs` |
| `UpdateDirectQueryDataSourceResponse` | `src/AmazonOpensearch/Models/UpdateDirectQueryDataSourceResponse.cs` |
| `UpdateDirectQueryDataSourceError` | `src/AmazonOpensearch/Errors/UpdateDirectQueryDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateVpcEndpoint2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVpcEndpoint2(UpdateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateVpcEndpointResponse`
- **Result**: `Task<ApiResult<UpdateVpcEndpointResponse, UpdateVpcEndpoint2Error>> UpdateVpcEndpoint2AsResult(UpdateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVpcEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVpcEndpoint2Request` | `src/AmazonOpensearch/Requests/OpenSearch/UpdateVpcEndpoint2Request.cs` |
| `OpensearchVpcEndpointsUpdate202111Request` | `src/AmazonOpensearch/Models/OpensearchVpcEndpointsUpdate202111Request.cs` |
| `UpdateVpcEndpointResponse` | `src/AmazonOpensearch/Models/UpdateVpcEndpointResponse.cs` |
| `UpdateVpcEndpoint2Error` | `src/AmazonOpensearch/Errors/UpdateVpcEndpoint2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpgradeDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpgradeDomain(UpgradeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpgradeDomainResponse`
- **Result**: `Task<ApiResult<UpgradeDomainResponse, UpgradeDomainError>> UpgradeDomainAsResult(UpgradeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpgradeDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpgradeDomainRequest` | `src/AmazonOpensearch/Requests/OpenSearch/UpgradeDomainRequest.cs` |
| `OpensearchUpgradeDomain202111Request` | `src/AmazonOpensearch/Models/OpensearchUpgradeDomain202111Request.cs` |
| `UpgradeDomainResponse` | `src/AmazonOpensearch/Models/UpgradeDomainResponse.cs` |
| `UpgradeDomainError` | `src/AmazonOpensearch/Errors/UpgradeDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

