<!-- Generated file — do not edit; regenerated with the SDK. -->

# Capability — operations

Accessor: `client.Capability` · Source: `src/AmazonOpensearch/Api/Capability.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterCapability

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterCapability(DeregisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `CapabilityName`
- **Returns**: `DeregisterCapabilityResponse`
- **Result**: `Task<ApiResult<DeregisterCapabilityResponse, DeregisterCapabilityError>> DeregisterCapabilityAsResult(DeregisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterCapabilityRequest` | `src/AmazonOpensearch/Requests/Capability/DeregisterCapabilityRequest.cs` |
| `DeregisterCapabilityResponse` | `src/AmazonOpensearch/Models/DeregisterCapabilityResponse.cs` |
| `DeregisterCapabilityError` | `src/AmazonOpensearch/Errors/DeregisterCapabilityError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetCapability

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCapability(GetCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `CapabilityName`
- **Returns**: `GetCapabilityResponse`
- **Result**: `Task<ApiResult<GetCapabilityResponse, GetCapabilityError>> GetCapabilityAsResult(GetCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapabilityRequest` | `src/AmazonOpensearch/Requests/Capability/GetCapabilityRequest.cs` |
| `GetCapabilityResponse` | `src/AmazonOpensearch/Models/GetCapabilityResponse.cs` |
| `GetCapabilityError` | `src/AmazonOpensearch/Errors/GetCapabilityError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RegisterCapability

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCapability(RegisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `RegisterCapabilityResponse`
- **Result**: `Task<ApiResult<RegisterCapabilityResponse, RegisterCapabilityError>> RegisterCapabilityAsResult(RegisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCapabilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCapabilityRequest` | `src/AmazonOpensearch/Requests/Capability/RegisterCapabilityRequest.cs` |
| `OpensearchApplicationCapabilityRegister202111Request` | `src/AmazonOpensearch/Models/OpensearchApplicationCapabilityRegister202111Request.cs` |
| `RegisterCapabilityResponse` | `src/AmazonOpensearch/Models/RegisterCapabilityResponse.cs` |
| `RegisterCapabilityError` | `src/AmazonOpensearch/Errors/RegisterCapabilityError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonOpensearch/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

