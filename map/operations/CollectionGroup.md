<!-- Generated file — do not edit; regenerated with the SDK. -->

# CollectionGroup — operations

Accessor: `client.CollectionGroup` · Source: `src/AmazonOpensearch/Api/CollectionGroup.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetCollectionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCollectionGroup(BatchGetCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetCollectionGroupError>> BatchGetCollectionGroupAsResult(BatchGetCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCollectionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCollectionGroupOperationRequest` | `src/AmazonOpensearch/Requests/CollectionGroup/BatchGetCollectionGroupOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceCollectionGroupApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceCollectionGroupApi.cs` |
| `BatchGetCollectionGroupError` | `src/AmazonOpensearch/Errors/BatchGetCollectionGroupError.cs` |

### CreateCollectionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCollectionGroup(CreateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCollectionGroupError>> CreateCollectionGroupAsResult(CreateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCollectionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCollectionGroupOperationRequest` | `src/AmazonOpensearch/Requests/CollectionGroup/CreateCollectionGroupOperationRequest.cs` |
| `XAmzTargetCreateCollectionGroup` | `src/AmazonOpensearch/Models/Enums/XAmzTargetCreateCollectionGroup.cs` |
| `CreateCollectionGroupError` | `src/AmazonOpensearch/Errors/CreateCollectionGroupError.cs` |

### DeleteCollectionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCollectionGroup(DeleteCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCollectionGroupError>> DeleteCollectionGroupAsResult(DeleteCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCollectionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCollectionGroupOperationRequest` | `src/AmazonOpensearch/Requests/CollectionGroup/DeleteCollectionGroupOperationRequest.cs` |
| `XAmzTargetDeleteCollectionGroup` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteCollectionGroup.cs` |
| `DeleteCollectionGroupError` | `src/AmazonOpensearch/Errors/DeleteCollectionGroupError.cs` |

### ListCollectionGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollectionGroups(ListCollectionGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListCollectionGroupsError>> ListCollectionGroupsAsResult(ListCollectionGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCollectionGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollectionGroupsOperationRequest` | `src/AmazonOpensearch/Requests/CollectionGroup/ListCollectionGroupsOperationRequest.cs` |
| `XAmzTargetListCollectionGroups` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListCollectionGroups.cs` |
| `ListCollectionGroupsError` | `src/AmazonOpensearch/Errors/ListCollectionGroupsError.cs` |

### UpdateCollectionGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCollectionGroup(UpdateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateCollectionGroupError>> UpdateCollectionGroupAsResult(UpdateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCollectionGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCollectionGroupOperationRequest` | `src/AmazonOpensearch/Requests/CollectionGroup/UpdateCollectionGroupOperationRequest.cs` |
| `XAmzTargetUpdateCollectionGroup` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateCollectionGroup.cs` |
| `UpdateCollectionGroupError` | `src/AmazonOpensearch/Errors/UpdateCollectionGroupError.cs` |

