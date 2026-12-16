<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonOpensearch/Api/Operations.cs` · 29 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptInboundConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInboundConnection(AcceptInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectionId`
- **Returns**: `AcceptInboundConnectionResponse`
- **Result**: `Task<ApiResult<AcceptInboundConnectionResponse, AcceptInboundConnectionError>> AcceptInboundConnectionAsResult(AcceptInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptInboundConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInboundConnectionRequest` | `src/AmazonOpensearch/Requests/Operations/AcceptInboundConnectionRequest.cs` |
| `AcceptInboundConnectionResponse` | `src/AmazonOpensearch/Models/AcceptInboundConnectionResponse.cs` |
| `AcceptInboundConnectionError` | `src/AmazonOpensearch/Errors/AcceptInboundConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### AcceptInboundCrossClusterSearchConnection2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInboundCrossClusterSearchConnection2(AcceptInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `AcceptInboundCrossClusterSearchConnectionResponse`
- **Result**: `Task<ApiResult<AcceptInboundCrossClusterSearchConnectionResponse, AcceptInboundCrossClusterSearchConnection2Error>> AcceptInboundCrossClusterSearchConnection2AsResult(AcceptInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptInboundCrossClusterSearchConnection2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInboundCrossClusterSearchConnection2Request` | `src/AmazonOpensearch/Requests/Operations/AcceptInboundCrossClusterSearchConnection2Request.cs` |
| `AcceptInboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/AcceptInboundCrossClusterSearchConnectionResponse.cs` |
| `AcceptInboundCrossClusterSearchConnection2Error` | `src/AmazonOpensearch/Errors/AcceptInboundCrossClusterSearchConnection2Error.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### AttachDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AttachDataSource(AttachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AttachDataSourceResponse`
- **Result**: `Task<ApiResult<AttachDataSourceResponse, AttachDataSourceError>> AttachDataSourceAsResult(AttachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AttachDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachDataSourceRequest` | `src/AmazonOpensearch/Requests/Operations/AttachDataSourceRequest.cs` |
| `OpensearchApplicationAttachDataSource202111Request` | `src/AmazonOpensearch/Models/OpensearchApplicationAttachDataSource202111Request.cs` |
| `AttachDataSourceResponse` | `src/AmazonOpensearch/Models/AttachDataSourceResponse.cs` |
| `AttachDataSourceError` | `src/AmazonOpensearch/Errors/AttachDataSourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### BatchGetEffectiveLifecyclePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetEffectiveLifecyclePolicy(BatchGetEffectiveLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetEffectiveLifecyclePolicyError>> BatchGetEffectiveLifecyclePolicyAsResult(BatchGetEffectiveLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetEffectiveLifecyclePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetEffectiveLifecyclePolicyOperationRequest` | `src/AmazonOpensearch/Requests/Operations/BatchGetEffectiveLifecyclePolicyOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceOperationsApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceOperationsApi.cs` |
| `BatchGetEffectiveLifecyclePolicyError` | `src/AmazonOpensearch/Errors/BatchGetEffectiveLifecyclePolicyError.cs` |

### BatchGetVpcEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetVpcEndpoint(BatchGetVpcEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetVpcEndpointError>> BatchGetVpcEndpointAsResult(BatchGetVpcEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetVpcEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetVpcEndpointOperationRequest` | `src/AmazonOpensearch/Requests/Operations/BatchGetVpcEndpointOperationRequest.cs` |
| `XAmzTargetBatchGetVpcEndpoint` | `src/AmazonOpensearch/Models/Enums/XAmzTargetBatchGetVpcEndpoint.cs` |
| `BatchGetVpcEndpointError` | `src/AmazonOpensearch/Errors/BatchGetVpcEndpointError.cs` |

### DescribeDataSourceAttachment

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataSourceAttachment(DescribeDataSourceAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DescribeDataSourceAttachmentResponse`
- **Result**: `Task<ApiResult<DescribeDataSourceAttachmentResponse, DescribeDataSourceAttachmentError>> DescribeDataSourceAttachmentAsResult(DescribeDataSourceAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDataSourceAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDataSourceAttachmentRequest` | `src/AmazonOpensearch/Requests/Operations/DescribeDataSourceAttachmentRequest.cs` |
| `OpensearchApplicationDescribeDataSourceAttachment202111Request` | `src/AmazonOpensearch/Models/OpensearchApplicationDescribeDataSourceAttachment202111Request.cs` |
| `DescribeDataSourceAttachmentResponse` | `src/AmazonOpensearch/Models/DescribeDataSourceAttachmentResponse.cs` |
| `DescribeDataSourceAttachmentError` | `src/AmazonOpensearch/Errors/DescribeDataSourceAttachmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainHealth

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainHealth(DescribeDomainHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeDomainHealthResponse`
- **Result**: `Task<ApiResult<DescribeDomainHealthResponse, DescribeDomainHealthError>> DescribeDomainHealthAsResult(DescribeDomainHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainHealthRequest` | `src/AmazonOpensearch/Requests/Operations/DescribeDomainHealthRequest.cs` |
| `DescribeDomainHealthResponse` | `src/AmazonOpensearch/Models/DescribeDomainHealthResponse.cs` |
| `DescribeDomainHealthError` | `src/AmazonOpensearch/Errors/DescribeDomainHealthError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainNodes

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainNodes(DescribeDomainNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeDomainNodesResponse`
- **Result**: `Task<ApiResult<DescribeDomainNodesResponse, DescribeDomainNodesError>> DescribeDomainNodesAsResult(DescribeDomainNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDomainNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetDependencyFailureException([NotNullWhen(true)] out DependencyFailureException? value)` [424] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainNodesRequest` | `src/AmazonOpensearch/Requests/Operations/DescribeDomainNodesRequest.cs` |
| `DescribeDomainNodesResponse` | `src/AmazonOpensearch/Models/DescribeDomainNodesResponse.cs` |
| `DescribeDomainNodesError` | `src/AmazonOpensearch/Errors/DescribeDomainNodesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `DependencyFailureException` | `src/AmazonOpensearch/Models/DependencyFailureException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDryRunProgress

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDryRunProgress(DescribeDryRunProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `dryRunId` ← `DryRunId`, `loadDryRunConfig` ← `LoadDryRunConfig`
- **Returns**: `DescribeDryRunProgressResponse`
- **Result**: `Task<ApiResult<DescribeDryRunProgressResponse, DescribeDryRunProgressError>> DescribeDryRunProgressAsResult(DescribeDryRunProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDryRunProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDryRunProgressRequest` | `src/AmazonOpensearch/Requests/Operations/DescribeDryRunProgressRequest.cs` |
| `DescribeDryRunProgressResponse` | `src/AmazonOpensearch/Models/DescribeDryRunProgressResponse.cs` |
| `DescribeDryRunProgressError` | `src/AmazonOpensearch/Errors/DescribeDryRunProgressError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DetachDataSource

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DetachDataSource(DetachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DetachDataSourceResponse`
- **Result**: `Task<ApiResult<DetachDataSourceResponse, DetachDataSourceError>> DetachDataSourceAsResult(DetachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DetachDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachDataSourceRequest` | `src/AmazonOpensearch/Requests/Operations/DetachDataSourceRequest.cs` |
| `OpensearchApplicationDetachDataSource202111Request` | `src/AmazonOpensearch/Models/OpensearchApplicationDetachDataSource202111Request.cs` |
| `DetachDataSourceResponse` | `src/AmazonOpensearch/Models/DetachDataSourceResponse.cs` |
| `DetachDataSourceError` | `src/AmazonOpensearch/Errors/DetachDataSourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetAccountSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountSettings(GetAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAccountSettingsError>> GetAccountSettingsAsResult(GetAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountSettingsRequest` | `src/AmazonOpensearch/Requests/Operations/GetAccountSettingsRequest.cs` |
| `XAmzTargetGetAccountSettings` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetAccountSettings.cs` |
| `GetAccountSettingsError` | `src/AmazonOpensearch/Errors/GetAccountSettingsError.cs` |

### GetDomainMaintenanceStatus

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDomainMaintenanceStatus(GetDomainMaintenanceStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`, `MaintenanceId`
- **Query params (wire ← C#)**: `maintenanceId` ← `MaintenanceId`
- **Returns**: `GetDomainMaintenanceStatusResponse`
- **Result**: `Task<ApiResult<GetDomainMaintenanceStatusResponse, GetDomainMaintenanceStatusError>> GetDomainMaintenanceStatusAsResult(GetDomainMaintenanceStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDomainMaintenanceStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDomainMaintenanceStatusRequest` | `src/AmazonOpensearch/Requests/Operations/GetDomainMaintenanceStatusRequest.cs` |
| `GetDomainMaintenanceStatusResponse` | `src/AmazonOpensearch/Models/GetDomainMaintenanceStatusResponse.cs` |
| `GetDomainMaintenanceStatusError` | `src/AmazonOpensearch/Errors/GetDomainMaintenanceStatusError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetPackageVersionHistory

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageVersionHistory(GetPackageVersionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetPackageVersionHistoryResponse`
- **Result**: `Task<ApiResult<GetPackageVersionHistoryResponse, GetPackageVersionHistoryError>> GetPackageVersionHistoryAsResult(GetPackageVersionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageVersionHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageVersionHistoryRequest` | `src/AmazonOpensearch/Requests/Operations/GetPackageVersionHistoryRequest.cs` |
| `GetPackageVersionHistoryResponse` | `src/AmazonOpensearch/Models/GetPackageVersionHistoryResponse.cs` |
| `GetPackageVersionHistoryError` | `src/AmazonOpensearch/Errors/GetPackageVersionHistoryError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetPackageVersionHistory1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageVersionHistory1(GetPackageVersionHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsGetPackageVersionHistoryResponse`
- **Result**: `Task<ApiResult<EsGetPackageVersionHistoryResponse, GetPackageVersionHistory1Error>> GetPackageVersionHistory1AsResult(GetPackageVersionHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageVersionHistory1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageVersionHistory1Request` | `src/AmazonOpensearch/Requests/Operations/GetPackageVersionHistory1Request.cs` |
| `EsGetPackageVersionHistoryResponse` | `src/AmazonOpensearch/Models/EsGetPackageVersionHistoryResponse.cs` |
| `GetPackageVersionHistory1Error` | `src/AmazonOpensearch/Errors/GetPackageVersionHistory1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetPoliciesStats

- **Auth**: `options.Sigv4`
- **Signature**: `GetPoliciesStats(GetPoliciesStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPoliciesStatsError>> GetPoliciesStatsAsResult(GetPoliciesStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPoliciesStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPoliciesStatsRequest` | `src/AmazonOpensearch/Requests/Operations/GetPoliciesStatsRequest.cs` |
| `XAmzTargetGetPoliciesStats` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetPoliciesStats.cs` |
| `GetPoliciesStatsError` | `src/AmazonOpensearch/Errors/GetPoliciesStatsError.cs` |

### ListDataSourceAttachments

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSourceAttachments(ListDataSourceAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ListDataSourceAttachmentsResponse`
- **Result**: `Task<ApiResult<ListDataSourceAttachmentsResponse, ListDataSourceAttachmentsError>> ListDataSourceAttachmentsAsResult(ListDataSourceAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSourceAttachmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSourceAttachmentsRequest` | `src/AmazonOpensearch/Requests/Operations/ListDataSourceAttachmentsRequest.cs` |
| `OpensearchApplicationListDataSourceAttachments202111Request` | `src/AmazonOpensearch/Models/OpensearchApplicationListDataSourceAttachments202111Request.cs` |
| `ListDataSourceAttachmentsResponse` | `src/AmazonOpensearch/Models/ListDataSourceAttachmentsResponse.cs` |
| `ListDataSourceAttachmentsError` | `src/AmazonOpensearch/Errors/ListDataSourceAttachmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDomainMaintenances

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainMaintenances(ListDomainMaintenancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `action` ← `Action`, `status` ← `Status`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDomainMaintenancesResponse`
- **Result**: `Task<ApiResult<ListDomainMaintenancesResponse, ListDomainMaintenancesError>> ListDomainMaintenancesAsResult(ListDomainMaintenancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainMaintenancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainMaintenancesRequest` | `src/AmazonOpensearch/Requests/Operations/ListDomainMaintenancesRequest.cs` |
| `ActionListDomainMaintenances` | `src/AmazonOpensearch/Models/Enums/ActionListDomainMaintenances.cs` |
| `StatusListDomainMaintenances` | `src/AmazonOpensearch/Models/Enums/StatusListDomainMaintenances.cs` |
| `ListDomainMaintenancesResponse` | `src/AmazonOpensearch/Models/ListDomainMaintenancesResponse.cs` |
| `ListDomainMaintenancesError` | `src/AmazonOpensearch/Errors/ListDomainMaintenancesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListScheduledActions

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListScheduledActions(ListScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListScheduledActionsResponse`
- **Result**: `Task<ApiResult<ListScheduledActionsResponse, ListScheduledActionsError>> ListScheduledActionsAsResult(ListScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListScheduledActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScheduledActionsRequest` | `src/AmazonOpensearch/Requests/Operations/ListScheduledActionsRequest.cs` |
| `ListScheduledActionsResponse` | `src/AmazonOpensearch/Models/ListScheduledActionsResponse.cs` |
| `ListScheduledActionsError` | `src/AmazonOpensearch/Errors/ListScheduledActionsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RejectInboundConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RejectInboundConnection(RejectInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConnectionId`
- **Returns**: `RejectInboundConnectionResponse`
- **Result**: `Task<ApiResult<RejectInboundConnectionResponse, RejectInboundConnectionError>> RejectInboundConnectionAsResult(RejectInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectInboundConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectInboundConnectionRequest` | `src/AmazonOpensearch/Requests/Operations/RejectInboundConnectionRequest.cs` |
| `RejectInboundConnectionResponse` | `src/AmazonOpensearch/Models/RejectInboundConnectionResponse.cs` |
| `RejectInboundConnectionError` | `src/AmazonOpensearch/Errors/RejectInboundConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### RejectInboundCrossClusterSearchConnection2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RejectInboundCrossClusterSearchConnection2(RejectInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `RejectInboundCrossClusterSearchConnectionResponse`
- **Result**: `Task<ApiResult<RejectInboundCrossClusterSearchConnectionResponse, RejectInboundCrossClusterSearchConnection2Error>> RejectInboundCrossClusterSearchConnection2AsResult(RejectInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RejectInboundCrossClusterSearchConnection2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectInboundCrossClusterSearchConnection2Request` | `src/AmazonOpensearch/Requests/Operations/RejectInboundCrossClusterSearchConnection2Request.cs` |
| `RejectInboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/RejectInboundCrossClusterSearchConnectionResponse.cs` |
| `RejectInboundCrossClusterSearchConnection2Error` | `src/AmazonOpensearch/Errors/RejectInboundCrossClusterSearchConnection2Error.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### StartDomainMaintenance

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartDomainMaintenance(StartDomainMaintenanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `StartDomainMaintenanceResponse`
- **Result**: `Task<ApiResult<StartDomainMaintenanceResponse, StartDomainMaintenanceError>> StartDomainMaintenanceAsResult(StartDomainMaintenanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDomainMaintenanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDomainMaintenanceRequest` | `src/AmazonOpensearch/Requests/Operations/StartDomainMaintenanceRequest.cs` |
| `OpensearchDomainDomainMaintenance202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainDomainMaintenance202111Request.cs` |
| `StartDomainMaintenanceResponse` | `src/AmazonOpensearch/Models/StartDomainMaintenanceResponse.cs` |
| `StartDomainMaintenanceError` | `src/AmazonOpensearch/Errors/StartDomainMaintenanceError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonOpensearch/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonOpensearch/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonOpensearch/Errors/TagResourceError.cs` |

### TagResourceAmazonOpenSearchServiceOperationsApi

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonOpenSearchServiceOperationsApi(TagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceAmazonOpenSearchServiceOperationsApiError>> TagResourceAmazonOpenSearchServiceOperationsApiAsResult(TagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceAmazonOpenSearchServiceOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonOpenSearchServiceOperationsApiRequest` | `src/AmazonOpensearch/Requests/Operations/TagResourceAmazonOpenSearchServiceOperationsApiRequest.cs` |
| `OsisTagResource202211Request` | `src/AmazonOpensearch/Models/OsisTagResource202211Request.cs` |
| `TagResourceAmazonOpenSearchServiceOperationsApiError` | `src/AmazonOpensearch/Errors/TagResourceAmazonOpenSearchServiceOperationsApiError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonOpensearch/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonOpensearch/Errors/UntagResourceError.cs` |

### UntagResourceAmazonOpenSearchServiceOperationsApi

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonOpenSearchServiceOperationsApi(UntagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceAmazonOpenSearchServiceOperationsApiError>> UntagResourceAmazonOpenSearchServiceOperationsApiAsResult(UntagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceAmazonOpenSearchServiceOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonOpenSearchServiceOperationsApiRequest` | `src/AmazonOpensearch/Requests/Operations/UntagResourceAmazonOpenSearchServiceOperationsApiRequest.cs` |
| `OsisUntagResource202211Request` | `src/AmazonOpensearch/Models/OsisUntagResource202211Request.cs` |
| `UntagResourceAmazonOpenSearchServiceOperationsApiError` | `src/AmazonOpensearch/Errors/UntagResourceAmazonOpenSearchServiceOperationsApiError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### UpdateAccountSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccountSettings(UpdateAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAccountSettingsError>> UpdateAccountSettingsAsResult(UpdateAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAccountSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAccountSettingsOperationRequest` | `src/AmazonOpensearch/Requests/Operations/UpdateAccountSettingsOperationRequest.cs` |
| `XAmzTargetUpdateAccountSettings` | `src/AmazonOpensearch/Models/Enums/XAmzTargetUpdateAccountSettings.cs` |
| `UpdateAccountSettingsError` | `src/AmazonOpensearch/Errors/UpdateAccountSettingsError.cs` |

### UpdateClone

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClone(UpdateCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateCloneResponse`
- **Result**: `Task<ApiResult<UpdateCloneResponse, UpdateCloneError>> UpdateCloneAsResult(UpdateCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCloneError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCloneRequest` | `src/AmazonOpensearch/Requests/Operations/UpdateCloneRequest.cs` |
| `OpensearchDomainClone202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainClone202111Request.cs` |
| `UpdateCloneResponse` | `src/AmazonOpensearch/Models/UpdateCloneResponse.cs` |
| `UpdateCloneError` | `src/AmazonOpensearch/Errors/UpdateCloneError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateClone1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClone1(UpdateClone1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateCloneResponse`
- **Result**: `Task<ApiResult<UpdateCloneResponse, UpdateClone1Error>> UpdateClone1AsResult(UpdateClone1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClone1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClone1Request` | `src/AmazonOpensearch/Requests/Operations/UpdateClone1Request.cs` |
| `EsDomainClone201511Request` | `src/AmazonOpensearch/Models/EsDomainClone201511Request.cs` |
| `UpdateCloneResponse` | `src/AmazonOpensearch/Models/UpdateCloneResponse.cs` |
| `UpdateClone1Error` | `src/AmazonOpensearch/Errors/UpdateClone1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateScheduledAction

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScheduledAction(UpdateScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateScheduledActionResponse`
- **Result**: `Task<ApiResult<UpdateScheduledActionResponse, UpdateScheduledActionError>> UpdateScheduledActionAsResult(UpdateScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduledActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledActionRequest` | `src/AmazonOpensearch/Requests/Operations/UpdateScheduledActionRequest.cs` |
| `OpensearchDomainScheduledActionUpdate202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainScheduledActionUpdate202111Request.cs` |
| `UpdateScheduledActionResponse` | `src/AmazonOpensearch/Models/UpdateScheduledActionResponse.cs` |
| `UpdateScheduledActionError` | `src/AmazonOpensearch/Errors/UpdateScheduledActionError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

