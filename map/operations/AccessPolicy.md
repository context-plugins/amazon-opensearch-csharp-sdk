<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPolicy — operations

Accessor: `client.AccessPolicy` · Source: `src/AmazonOpensearch/Api/AccessPolicy.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessPolicy(CreateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAccessPolicyError>> CreateAccessPolicyAsResult(CreateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessPolicyOperationRequest` | `src/AmazonOpensearch/Requests/AccessPolicy/CreateAccessPolicyOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonOpensearch/Models/Enums/XAmzTarget.cs` |
| `CreateAccessPolicyError` | `src/AmazonOpensearch/Errors/CreateAccessPolicyError.cs` |

### DeleteAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessPolicy(DeleteAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccessPolicyError>> DeleteAccessPolicyAsResult(DeleteAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessPolicyOperationRequest` | `src/AmazonOpensearch/Requests/AccessPolicy/DeleteAccessPolicyOperationRequest.cs` |
| `XAmzTargetDeleteAccessPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteAccessPolicy.cs` |
| `DeleteAccessPolicyError` | `src/AmazonOpensearch/Errors/DeleteAccessPolicyError.cs` |

### GetAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccessPolicy(GetAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccessPolicyError>> GetAccessPolicyAsResult(GetAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyOperationRequest` | `src/AmazonOpensearch/Requests/AccessPolicy/GetAccessPolicyOperationRequest.cs` |
| `XAmzTargetGetAccessPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetAccessPolicy.cs` |
| `GetAccessPolicyError` | `src/AmazonOpensearch/Errors/GetAccessPolicyError.cs` |

### ListAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessPolicies(ListAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAccessPoliciesError>> ListAccessPoliciesAsResult(ListAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessPoliciesOperationRequest` | `src/AmazonOpensearch/Requests/AccessPolicy/ListAccessPoliciesOperationRequest.cs` |
| `XAmzTargetListAccessPolicies` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListAccessPolicies.cs` |
| `ListAccessPoliciesError` | `src/AmazonOpensearch/Errors/ListAccessPoliciesError.cs` |

### UpdateAccessPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccessPolicy(UpdateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAccessPolicyError>> UpdateAccessPolicyAsResult(UpdateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccessPolicyOperationRequest` | `src/AmazonOpensearch/Requests/AccessPolicy/UpdateAccessPolicyOperationRequest.cs` |
| `XAmzTargetUpdateAccessPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateAccessPolicy.cs` |
| `UpdateAccessPolicyError` | `src/AmazonOpensearch/Errors/UpdateAccessPolicyError.cs` |

