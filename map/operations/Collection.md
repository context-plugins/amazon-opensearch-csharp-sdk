<!-- Generated file — do not edit; regenerated with the SDK. -->

# Collection — operations

Accessor: `client.Collection` · Source: `src/AmazonOpensearch/Api/Collection.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetCollection

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCollection(BatchGetCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetCollectionError>> BatchGetCollectionAsResult(BatchGetCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCollectionOperationRequest` | `src/AmazonOpensearch/Requests/Collection/BatchGetCollectionOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceCollectionApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceCollectionApi.cs` |
| `BatchGetCollectionError` | `src/AmazonOpensearch/Errors/BatchGetCollectionError.cs` |

### CreateCollection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCollection(CreateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCollectionError>> CreateCollectionAsResult(CreateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCollectionOperationRequest` | `src/AmazonOpensearch/Requests/Collection/CreateCollectionOperationRequest.cs` |
| `XAmzTargetCreateCollection` | `src/AmazonOpensearch/Models/Enums/XAmzTargetCreateCollection.cs` |
| `CreateCollectionError` | `src/AmazonOpensearch/Errors/CreateCollectionError.cs` |

### DeleteCollection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCollection(DeleteCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCollectionError>> DeleteCollectionAsResult(DeleteCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCollectionOperationRequest` | `src/AmazonOpensearch/Requests/Collection/DeleteCollectionOperationRequest.cs` |
| `XAmzTargetDeleteCollection` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteCollection.cs` |
| `DeleteCollectionError` | `src/AmazonOpensearch/Errors/DeleteCollectionError.cs` |

### ListCollections

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollections(ListCollectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListCollectionsError>> ListCollectionsAsResult(ListCollectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCollectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollectionsOperationRequest` | `src/AmazonOpensearch/Requests/Collection/ListCollectionsOperationRequest.cs` |
| `XAmzTargetListCollections` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListCollections.cs` |
| `ListCollectionsError` | `src/AmazonOpensearch/Errors/ListCollectionsError.cs` |

### UpdateCollection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCollection(UpdateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateCollectionError>> UpdateCollectionAsResult(UpdateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCollectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCollectionOperationRequest` | `src/AmazonOpensearch/Requests/Collection/UpdateCollectionOperationRequest.cs` |
| `XAmzTargetUpdateCollection` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateCollection.cs` |
| `UpdateCollectionError` | `src/AmazonOpensearch/Errors/UpdateCollectionError.cs` |

