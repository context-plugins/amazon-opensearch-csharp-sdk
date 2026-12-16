<!-- Generated file — do not edit; regenerated with the SDK. -->

# Config — operations

Accessor: `client.Config` · Source: `src/AmazonOpensearch/Api/Config.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelDomainConfigChange

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelDomainConfigChange(CancelDomainConfigChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CancelDomainConfigChangeResponse`
- **Result**: `Task<ApiResult<CancelDomainConfigChangeResponse, CancelDomainConfigChangeError>> CancelDomainConfigChangeAsResult(CancelDomainConfigChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelDomainConfigChangeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelDomainConfigChangeRequest` | `src/AmazonOpensearch/Requests/Config/CancelDomainConfigChangeRequest.cs` |
| `OpensearchDomainConfigCancel202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainConfigCancel202111Request.cs` |
| `CancelDomainConfigChangeResponse` | `src/AmazonOpensearch/Models/CancelDomainConfigChangeResponse.cs` |
| `CancelDomainConfigChangeError` | `src/AmazonOpensearch/Errors/CancelDomainConfigChangeError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CancelDomainConfigChange1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelDomainConfigChange1(CancelDomainConfigChange1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CancelDomainConfigChangeResponse`
- **Result**: `Task<ApiResult<CancelDomainConfigChangeResponse, CancelDomainConfigChange1Error>> CancelDomainConfigChange1AsResult(CancelDomainConfigChange1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelDomainConfigChange1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelDomainConfigChange1Request` | `src/AmazonOpensearch/Requests/Config/CancelDomainConfigChange1Request.cs` |
| `EsDomainConfigCancel201511Request` | `src/AmazonOpensearch/Models/EsDomainConfigCancel201511Request.cs` |
| `CancelDomainConfigChangeResponse` | `src/AmazonOpensearch/Models/CancelDomainConfigChangeResponse.cs` |
| `CancelDomainConfigChange1Error` | `src/AmazonOpensearch/Errors/CancelDomainConfigChange1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainConfig

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainConfig(DescribeDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeDomainConfigResponse`
- **Result**: `Task<ApiResult<DescribeDomainConfigResponse, DescribeDomainConfigError>> DescribeDomainConfigAsResult(DescribeDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainConfigRequest` | `src/AmazonOpensearch/Requests/Config/DescribeDomainConfigRequest.cs` |
| `DescribeDomainConfigResponse` | `src/AmazonOpensearch/Models/DescribeDomainConfigResponse.cs` |
| `DescribeDomainConfigError` | `src/AmazonOpensearch/Errors/DescribeDomainConfigError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeElasticsearchDomainConfig

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeElasticsearchDomainConfig(DescribeElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeElasticsearchDomainConfigResponse`
- **Result**: `Task<ApiResult<DescribeElasticsearchDomainConfigResponse, DescribeElasticsearchDomainConfigError>> DescribeElasticsearchDomainConfigAsResult(DescribeElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeElasticsearchDomainConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeElasticsearchDomainConfigRequest` | `src/AmazonOpensearch/Requests/Config/DescribeElasticsearchDomainConfigRequest.cs` |
| `DescribeElasticsearchDomainConfigResponse` | `src/AmazonOpensearch/Models/DescribeElasticsearchDomainConfigResponse.cs` |
| `DescribeElasticsearchDomainConfigError` | `src/AmazonOpensearch/Errors/DescribeElasticsearchDomainConfigError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateDomainConfig

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainConfig(UpdateDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateDomainConfigResponse`
- **Result**: `Task<ApiResult<UpdateDomainConfigResponse, UpdateDomainConfigError>> UpdateDomainConfigAsResult(UpdateDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDomainConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainConfigRequest` | `src/AmazonOpensearch/Requests/Config/UpdateDomainConfigRequest.cs` |
| `OpensearchDomainConfig202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainConfig202111Request.cs` |
| `UpdateDomainConfigResponse` | `src/AmazonOpensearch/Models/UpdateDomainConfigResponse.cs` |
| `UpdateDomainConfigError` | `src/AmazonOpensearch/Errors/UpdateDomainConfigError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateElasticsearchDomainConfig

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateElasticsearchDomainConfig(UpdateElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateElasticsearchDomainConfigResponse`
- **Result**: `Task<ApiResult<UpdateElasticsearchDomainConfigResponse, UpdateElasticsearchDomainConfigError>> UpdateElasticsearchDomainConfigAsResult(UpdateElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateElasticsearchDomainConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateElasticsearchDomainConfigRequest` | `src/AmazonOpensearch/Requests/Config/UpdateElasticsearchDomainConfigRequest.cs` |
| `EsDomainConfig201511Request` | `src/AmazonOpensearch/Models/EsDomainConfig201511Request.cs` |
| `UpdateElasticsearchDomainConfigResponse` | `src/AmazonOpensearch/Models/UpdateElasticsearchDomainConfigResponse.cs` |
| `UpdateElasticsearchDomainConfigError` | `src/AmazonOpensearch/Errors/UpdateElasticsearchDomainConfigError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

