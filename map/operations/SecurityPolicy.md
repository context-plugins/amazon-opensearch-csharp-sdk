<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityPolicy — operations

Accessor: `client.SecurityPolicy` · Source: `src/AmazonOpensearch/Api/SecurityPolicy.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecurityPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityPolicy(CreateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSecurityPolicyError>> CreateSecurityPolicyAsResult(CreateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityPolicyOperationRequest` | `src/AmazonOpensearch/Requests/SecurityPolicy/CreateSecurityPolicyOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi.cs` |
| `CreateSecurityPolicyError` | `src/AmazonOpensearch/Errors/CreateSecurityPolicyError.cs` |

### DeleteSecurityPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityPolicy(DeleteSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSecurityPolicyError>> DeleteSecurityPolicyAsResult(DeleteSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityPolicyOperationRequest` | `src/AmazonOpensearch/Requests/SecurityPolicy/DeleteSecurityPolicyOperationRequest.cs` |
| `XAmzTargetDeleteSecurityPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteSecurityPolicy.cs` |
| `DeleteSecurityPolicyError` | `src/AmazonOpensearch/Errors/DeleteSecurityPolicyError.cs` |

### GetSecurityPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetSecurityPolicy(GetSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSecurityPolicyError>> GetSecurityPolicyAsResult(GetSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSecurityPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSecurityPolicyOperationRequest` | `src/AmazonOpensearch/Requests/SecurityPolicy/GetSecurityPolicyOperationRequest.cs` |
| `XAmzTargetGetSecurityPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetSecurityPolicy.cs` |
| `GetSecurityPolicyError` | `src/AmazonOpensearch/Errors/GetSecurityPolicyError.cs` |

### ListSecurityPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityPolicies(ListSecurityPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSecurityPoliciesError>> ListSecurityPoliciesAsResult(ListSecurityPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityPoliciesOperationRequest` | `src/AmazonOpensearch/Requests/SecurityPolicy/ListSecurityPoliciesOperationRequest.cs` |
| `XAmzTargetListSecurityPolicies` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListSecurityPolicies.cs` |
| `ListSecurityPoliciesError` | `src/AmazonOpensearch/Errors/ListSecurityPoliciesError.cs` |

### UpdateSecurityPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSecurityPolicy(UpdateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSecurityPolicyError>> UpdateSecurityPolicyAsResult(UpdateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSecurityPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityPolicyOperationRequest` | `src/AmazonOpensearch/Requests/SecurityPolicy/UpdateSecurityPolicyOperationRequest.cs` |
| `XAmzTargetUpdateSecurityPolicy` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateSecurityPolicy.cs` |
| `UpdateSecurityPolicyError` | `src/AmazonOpensearch/Errors/UpdateSecurityPolicyError.cs` |

