<!-- Generated file — do not edit; regenerated with the SDK. -->

# Replication — operations

Accessor: `client.Replication` · Source: `src/AmazonOpensearch/Api/Replication.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddReplicationPeer

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddReplicationPeer(AddReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AddReplicationPeerResponse`
- **Result**: `Task<ApiResult<AddReplicationPeerResponse, AddReplicationPeerError>> AddReplicationPeerAsResult(AddReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddReplicationPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddReplicationPeerRequest` | `src/AmazonOpensearch/Requests/Replication/AddReplicationPeerRequest.cs` |
| `OpensearchDomainReplicationAddPeer202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainReplicationAddPeer202111Request.cs` |
| `AddReplicationPeerResponse` | `src/AmazonOpensearch/Models/AddReplicationPeerResponse.cs` |
| `AddReplicationPeerError` | `src/AmazonOpensearch/Errors/AddReplicationPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainReplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainReplication(DescribeDomainReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeDomainReplicationResponse`
- **Result**: `Task<ApiResult<DescribeDomainReplicationResponse, DescribeDomainReplicationError>> DescribeDomainReplicationAsResult(DescribeDomainReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainReplicationRequest` | `src/AmazonOpensearch/Requests/Replication/DescribeDomainReplicationRequest.cs` |
| `DescribeDomainReplicationResponse` | `src/AmazonOpensearch/Models/DescribeDomainReplicationResponse.cs` |
| `DescribeDomainReplicationError` | `src/AmazonOpensearch/Errors/DescribeDomainReplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### FailoverReplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `FailoverReplication(FailoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `FailoverReplicationResponse`
- **Result**: `Task<ApiResult<FailoverReplicationResponse, FailoverReplicationError>> FailoverReplicationAsResult(FailoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverReplicationRequest` | `src/AmazonOpensearch/Requests/Replication/FailoverReplicationRequest.cs` |
| `OpensearchDomainReplicationFailover202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainReplicationFailover202111Request.cs` |
| `FailoverReplicationResponse` | `src/AmazonOpensearch/Models/FailoverReplicationResponse.cs` |
| `FailoverReplicationError` | `src/AmazonOpensearch/Errors/FailoverReplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RemoveReplicationPeer

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveReplicationPeer(RemoveReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `RemoveReplicationPeerResponse`
- **Result**: `Task<ApiResult<RemoveReplicationPeerResponse, RemoveReplicationPeerError>> RemoveReplicationPeerAsResult(RemoveReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveReplicationPeerError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveReplicationPeerRequest` | `src/AmazonOpensearch/Requests/Replication/RemoveReplicationPeerRequest.cs` |
| `OpensearchDomainReplicationRemovePeer202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainReplicationRemovePeer202111Request.cs` |
| `RemoveReplicationPeerResponse` | `src/AmazonOpensearch/Models/RemoveReplicationPeerResponse.cs` |
| `RemoveReplicationPeerError` | `src/AmazonOpensearch/Errors/RemoveReplicationPeerError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### SwitchoverReplication

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SwitchoverReplication(SwitchoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `SwitchoverReplicationResponse`
- **Result**: `Task<ApiResult<SwitchoverReplicationResponse, SwitchoverReplicationError>> SwitchoverReplicationAsResult(SwitchoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SwitchoverReplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SwitchoverReplicationRequest` | `src/AmazonOpensearch/Requests/Replication/SwitchoverReplicationRequest.cs` |
| `OpensearchDomainReplicationSwitchover202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainReplicationSwitchover202111Request.cs` |
| `SwitchoverReplicationResponse` | `src/AmazonOpensearch/Models/SwitchoverReplicationResponse.cs` |
| `SwitchoverReplicationError` | `src/AmazonOpensearch/Errors/SwitchoverReplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

