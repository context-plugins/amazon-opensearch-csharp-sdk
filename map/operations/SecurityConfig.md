<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityConfig — operations

Accessor: `client.SecurityConfig` · Source: `src/AmazonOpensearch/Api/SecurityConfig.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecurityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityConfig(CreateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSecurityConfigError>> CreateSecurityConfigAsResult(CreateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityConfigOperationRequest` | `src/AmazonOpensearch/Requests/SecurityConfig/CreateSecurityConfigOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceSecurityConfigApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceSecurityConfigApi.cs` |
| `CreateSecurityConfigError` | `src/AmazonOpensearch/Errors/CreateSecurityConfigError.cs` |

### DeleteSecurityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityConfig(DeleteSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSecurityConfigError>> DeleteSecurityConfigAsResult(DeleteSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityConfigOperationRequest` | `src/AmazonOpensearch/Requests/SecurityConfig/DeleteSecurityConfigOperationRequest.cs` |
| `XAmzTargetDeleteSecurityConfig` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteSecurityConfig.cs` |
| `DeleteSecurityConfigError` | `src/AmazonOpensearch/Errors/DeleteSecurityConfigError.cs` |

### GetSecurityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `GetSecurityConfig(GetSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSecurityConfigError>> GetSecurityConfigAsResult(GetSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSecurityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSecurityConfigOperationRequest` | `src/AmazonOpensearch/Requests/SecurityConfig/GetSecurityConfigOperationRequest.cs` |
| `XAmzTargetGetSecurityConfig` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetSecurityConfig.cs` |
| `GetSecurityConfigError` | `src/AmazonOpensearch/Errors/GetSecurityConfigError.cs` |

### ListSecurityConfigs

- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityConfigs(ListSecurityConfigsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSecurityConfigsError>> ListSecurityConfigsAsResult(ListSecurityConfigsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityConfigsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityConfigsOperationRequest` | `src/AmazonOpensearch/Requests/SecurityConfig/ListSecurityConfigsOperationRequest.cs` |
| `XAmzTargetListSecurityConfigs` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListSecurityConfigs.cs` |
| `ListSecurityConfigsError` | `src/AmazonOpensearch/Errors/ListSecurityConfigsError.cs` |

### UpdateSecurityConfig

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSecurityConfig(UpdateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSecurityConfigError>> UpdateSecurityConfigAsResult(UpdateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSecurityConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSecurityConfigOperationRequest` | `src/AmazonOpensearch/Requests/SecurityConfig/UpdateSecurityConfigOperationRequest.cs` |
| `XAmzTargetUpdateSecurityConfig` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateSecurityConfig.cs` |
| `UpdateSecurityConfigError` | `src/AmazonOpensearch/Errors/UpdateSecurityConfigError.cs` |

