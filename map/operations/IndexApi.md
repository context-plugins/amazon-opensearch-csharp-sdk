<!-- Generated file — do not edit; regenerated with the SDK. -->

# IndexApi — operations

Accessor: `client.IndexApi` · Source: `src/AmazonOpensearch/Api/IndexApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIndex

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateIndex(CreateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `CreateIndexResponse`
- **Result**: `Task<ApiResult<CreateIndexResponse, CreateIndexError>> CreateIndexAsResult(CreateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIndexOperationRequest` | `src/AmazonOpensearch/Requests/IndexApi/CreateIndexOperationRequest.cs` |
| `OpensearchDomainIndex202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainIndex202111Request.cs` |
| `CreateIndexResponse` | `src/AmazonOpensearch/Models/CreateIndexResponse.cs` |
| `CreateIndexError` | `src/AmazonOpensearch/Errors/CreateIndexError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `ThrottlingException` | `src/AmazonOpensearch/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateIndexAmazonOpenSearchServiceIndexApi

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIndexAmazonOpenSearchServiceIndexApi(CreateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateIndexAmazonOpenSearchServiceIndexApiError>> CreateIndexAmazonOpenSearchServiceIndexApiAsResult(CreateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIndexAmazonOpenSearchServiceIndexApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIndexAmazonOpenSearchServiceIndexApiRequest` | `src/AmazonOpensearch/Requests/IndexApi/CreateIndexAmazonOpenSearchServiceIndexApiRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceIndexApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceIndexApi.cs` |
| `CreateIndexAmazonOpenSearchServiceIndexApiError` | `src/AmazonOpensearch/Errors/CreateIndexAmazonOpenSearchServiceIndexApiError.cs` |

### DeleteIndex

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIndex(DeleteIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `IndexName`
- **Returns**: `DeleteIndexResponse`
- **Result**: `Task<ApiResult<DeleteIndexResponse, DeleteIndexError>> DeleteIndexAsResult(DeleteIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIndexOperationRequest` | `src/AmazonOpensearch/Requests/IndexApi/DeleteIndexOperationRequest.cs` |
| `DeleteIndexResponse` | `src/AmazonOpensearch/Models/DeleteIndexResponse.cs` |
| `DeleteIndexError` | `src/AmazonOpensearch/Errors/DeleteIndexError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `ThrottlingException` | `src/AmazonOpensearch/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteIndexAmazonOpenSearchServiceIndexApi

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIndexAmazonOpenSearchServiceIndexApi(DeleteIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteIndexAmazonOpenSearchServiceIndexApiError>> DeleteIndexAmazonOpenSearchServiceIndexApiAsResult(DeleteIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIndexAmazonOpenSearchServiceIndexApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIndexAmazonOpenSearchServiceIndexApiRequest` | `src/AmazonOpensearch/Requests/IndexApi/DeleteIndexAmazonOpenSearchServiceIndexApiRequest.cs` |
| `XAmzTargetDeleteIndex` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteIndex.cs` |
| `DeleteIndexAmazonOpenSearchServiceIndexApiError` | `src/AmazonOpensearch/Errors/DeleteIndexAmazonOpenSearchServiceIndexApiError.cs` |

### GetIndex

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIndex(GetIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `IndexName`
- **Returns**: `GetIndexResponse`
- **Result**: `Task<ApiResult<GetIndexResponse, GetIndexError>> GetIndexAsResult(GetIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIndexOperationRequest` | `src/AmazonOpensearch/Requests/IndexApi/GetIndexOperationRequest.cs` |
| `GetIndexResponse` | `src/AmazonOpensearch/Models/GetIndexResponse.cs` |
| `GetIndexError` | `src/AmazonOpensearch/Errors/GetIndexError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `ThrottlingException` | `src/AmazonOpensearch/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetIndexAmazonOpenSearchServiceIndexApi

- **Auth**: `options.Sigv4`
- **Signature**: `GetIndexAmazonOpenSearchServiceIndexApi(GetIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetIndexAmazonOpenSearchServiceIndexApiError>> GetIndexAmazonOpenSearchServiceIndexApiAsResult(GetIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIndexAmazonOpenSearchServiceIndexApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIndexAmazonOpenSearchServiceIndexApiRequest` | `src/AmazonOpensearch/Requests/IndexApi/GetIndexAmazonOpenSearchServiceIndexApiRequest.cs` |
| `XAmzTargetGetIndex` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetIndex.cs` |
| `GetIndexAmazonOpenSearchServiceIndexApiError` | `src/AmazonOpensearch/Errors/GetIndexAmazonOpenSearchServiceIndexApiError.cs` |

### UpdateIndex

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIndex(UpdateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `IndexName`
- **Returns**: `UpdateIndexResponse`
- **Result**: `Task<ApiResult<UpdateIndexResponse, UpdateIndexError>> UpdateIndexAsResult(UpdateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIndexError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIndexOperationRequest` | `src/AmazonOpensearch/Requests/IndexApi/UpdateIndexOperationRequest.cs` |
| `OpensearchDomainIndex202111RequestUpdateIndex` | `src/AmazonOpensearch/Models/OpensearchDomainIndex202111RequestUpdateIndex.cs` |
| `UpdateIndexResponse` | `src/AmazonOpensearch/Models/UpdateIndexResponse.cs` |
| `UpdateIndexError` | `src/AmazonOpensearch/Errors/UpdateIndexError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `ThrottlingException` | `src/AmazonOpensearch/Models/ThrottlingException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateIndexAmazonOpenSearchServiceIndexApi

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIndexAmazonOpenSearchServiceIndexApi(UpdateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateIndexAmazonOpenSearchServiceIndexApiError>> UpdateIndexAmazonOpenSearchServiceIndexApiAsResult(UpdateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateIndexAmazonOpenSearchServiceIndexApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIndexAmazonOpenSearchServiceIndexApiRequest` | `src/AmazonOpensearch/Requests/IndexApi/UpdateIndexAmazonOpenSearchServiceIndexApiRequest.cs` |
| `XAmzTargetUpdateIndex` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateIndex.cs` |
| `UpdateIndexAmazonOpenSearchServiceIndexApiError` | `src/AmazonOpensearch/Errors/UpdateIndexAmazonOpenSearchServiceIndexApiError.cs` |

