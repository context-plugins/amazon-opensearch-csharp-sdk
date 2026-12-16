<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataSourceApi — operations

Accessor: `client.DataSourceApi` · Source: `src/AmazonOpensearch/Api/DataSourceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddDataSource(AddDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AddDataSourceResponse`
- **Result**: `Task<ApiResult<AddDataSourceResponse, AddDataSourceError>> AddDataSourceAsResult(AddDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddDataSourceRequest` | `src/AmazonOpensearch/Requests/DataSourceApi/AddDataSourceRequest.cs` |
| `OpensearchDomainDataSource202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainDataSource202111Request.cs` |
| `AddDataSourceResponse` | `src/AmazonOpensearch/Models/AddDataSourceResponse.cs` |
| `AddDataSourceError` | `src/AmazonOpensearch/Errors/AddDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataSource(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `Name`
- **Returns**: `DeleteDataSourceResponse`
- **Result**: `Task<ApiResult<DeleteDataSourceResponse, DeleteDataSourceError>> DeleteDataSourceAsResult(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataSourceRequest` | `src/AmazonOpensearch/Requests/DataSourceApi/DeleteDataSourceRequest.cs` |
| `DeleteDataSourceResponse` | `src/AmazonOpensearch/Models/DeleteDataSourceResponse.cs` |
| `DeleteDataSourceError` | `src/AmazonOpensearch/Errors/DeleteDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSource(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `Name`
- **Returns**: `GetDataSourceResponse`
- **Result**: `Task<ApiResult<GetDataSourceResponse, GetDataSourceError>> GetDataSourceAsResult(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSourceRequest` | `src/AmazonOpensearch/Requests/DataSourceApi/GetDataSourceRequest.cs` |
| `GetDataSourceResponse` | `src/AmazonOpensearch/Models/GetDataSourceResponse.cs` |
| `GetDataSourceError` | `src/AmazonOpensearch/Errors/GetDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDataSources

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSources(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `ListDataSourcesResponse`
- **Result**: `Task<ApiResult<ListDataSourcesResponse, ListDataSourcesError>> ListDataSourcesAsResult(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourcesRequest` | `src/AmazonOpensearch/Requests/DataSourceApi/ListDataSourcesRequest.cs` |
| `ListDataSourcesResponse` | `src/AmazonOpensearch/Models/ListDataSourcesResponse.cs` |
| `ListDataSourcesError` | `src/AmazonOpensearch/Errors/ListDataSourcesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataSource(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `Name`
- **Returns**: `UpdateDataSourceResponse`
- **Result**: `Task<ApiResult<UpdateDataSourceResponse, UpdateDataSourceError>> UpdateDataSourceAsResult(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataSourceRequest` | `src/AmazonOpensearch/Requests/DataSourceApi/UpdateDataSourceRequest.cs` |
| `OpensearchDomainDataSource202111RequestUpdateDataSource` | `src/AmazonOpensearch/Models/OpensearchDomainDataSource202111RequestUpdateDataSource.cs` |
| `UpdateDataSourceResponse` | `src/AmazonOpensearch/Models/UpdateDataSourceResponse.cs` |
| `UpdateDataSourceError` | `src/AmazonOpensearch/Errors/UpdateDataSourceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

