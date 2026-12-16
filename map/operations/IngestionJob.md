<!-- Generated file — do not edit; regenerated with the SDK. -->

# IngestionJob — operations

Accessor: `client.IngestionJob` · Source: `src/AmazonOpensearch/Api/IngestionJob.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelIngestionJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelIngestionJob(CancelIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelIngestionJobError>> CancelIngestionJobAsResult(CancelIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelIngestionJobOperationRequest` | `src/AmazonOpensearch/Requests/IngestionJob/CancelIngestionJobOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceIngestionJobApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceIngestionJobApi.cs` |
| `CancelIngestionJobError` | `src/AmazonOpensearch/Errors/CancelIngestionJobError.cs` |

### CreateIngestionJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIngestionJob(CreateIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateIngestionJobError>> CreateIngestionJobAsResult(CreateIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIngestionJobOperationRequest` | `src/AmazonOpensearch/Requests/IngestionJob/CreateIngestionJobOperationRequest.cs` |
| `XAmzTargetCreateIngestionJob` | `src/AmazonOpensearch/Models/Enums/XAmzTargetCreateIngestionJob.cs` |
| `CreateIngestionJobError` | `src/AmazonOpensearch/Errors/CreateIngestionJobError.cs` |

### GetIngestionJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetIngestionJob(GetIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetIngestionJobError>> GetIngestionJobAsResult(GetIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIngestionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIngestionJobOperationRequest` | `src/AmazonOpensearch/Requests/IngestionJob/GetIngestionJobOperationRequest.cs` |
| `XAmzTargetGetIngestionJob` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetIngestionJob.cs` |
| `GetIngestionJobError` | `src/AmazonOpensearch/Errors/GetIngestionJobError.cs` |

### ListIngestionJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListIngestionJobs(ListIngestionJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListIngestionJobsError>> ListIngestionJobsAsResult(ListIngestionJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIngestionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIngestionJobsOperationRequest` | `src/AmazonOpensearch/Requests/IngestionJob/ListIngestionJobsOperationRequest.cs` |
| `XAmzTargetListIngestionJobs` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListIngestionJobs.cs` |
| `ListIngestionJobsError` | `src/AmazonOpensearch/Errors/ListIngestionJobsError.cs` |

