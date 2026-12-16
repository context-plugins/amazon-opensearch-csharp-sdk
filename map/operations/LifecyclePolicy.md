<!-- Generated file — do not edit; regenerated with the SDK. -->

# LifecyclePolicy — operations

Accessor: `client.LifecyclePolicy` · Source: `src/AmazonOpensearch/Api/LifecyclePolicy.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetLifecyclePolicy(BatchGetLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetLifecyclePolicyError>> BatchGetLifecyclePolicyAsResult(BatchGetLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetLifecyclePolicyOperationRequest` | `src/AmazonOpensearch/Requests/LifecyclePolicy/BatchGetLifecyclePolicyOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi.cs` |
| `BatchGetLifecyclePolicyError` | `src/AmazonOpensearch/Errors/BatchGetLifecyclePolicyError.cs` |

### CreateLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLifecyclePolicy(CreateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLifecyclePolicyError>> CreateLifecyclePolicyAsResult(CreateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLifecyclePolicyOperationRequest` | `src/AmazonOpensearch/Requests/LifecyclePolicy/CreateLifecyclePolicyOperationRequest.cs` |
| `XAmzTargetCreateLifecyclePolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetCreateLifecyclePolicy.cs` |
| `CreateLifecyclePolicyError` | `src/AmazonOpensearch/Errors/CreateLifecyclePolicyError.cs` |

### DeleteLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLifecyclePolicy(DeleteLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLifecyclePolicyError>> DeleteLifecyclePolicyAsResult(DeleteLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLifecyclePolicyOperationRequest` | `src/AmazonOpensearch/Requests/LifecyclePolicy/DeleteLifecyclePolicyOperationRequest.cs` |
| `XAmzTargetDeleteLifecyclePolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteLifecyclePolicy.cs` |
| `DeleteLifecyclePolicyError` | `src/AmazonOpensearch/Errors/DeleteLifecyclePolicyError.cs` |

### ListLifecyclePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListLifecyclePolicies(ListLifecyclePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLifecyclePoliciesError>> ListLifecyclePoliciesAsResult(ListLifecyclePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLifecyclePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLifecyclePoliciesOperationRequest` | `src/AmazonOpensearch/Requests/LifecyclePolicy/ListLifecyclePoliciesOperationRequest.cs` |
| `XAmzTargetListLifecyclePolicies` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListLifecyclePolicies.cs` |
| `ListLifecyclePoliciesError` | `src/AmazonOpensearch/Errors/ListLifecyclePoliciesError.cs` |

### UpdateLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLifecyclePolicy(UpdateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateLifecyclePolicyError>> UpdateLifecyclePolicyAsResult(UpdateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLifecyclePolicyOperationRequest` | `src/AmazonOpensearch/Requests/LifecyclePolicy/UpdateLifecyclePolicyOperationRequest.cs` |
| `XAmzTargetUpdateLifecyclePolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateLifecyclePolicy.cs` |
| `UpdateLifecyclePolicyError` | `src/AmazonOpensearch/Errors/UpdateLifecyclePolicyError.cs` |

