<!-- Generated file — do not edit; regenerated with the SDK. -->

# IngestionStream — operations

Accessor: `client.IngestionStream` · Source: `src/AmazonOpensearch/Api/IngestionStream.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIngestionStream

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIngestionStream(CreateIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateIngestionStreamError>> CreateIngestionStreamAsResult(CreateIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateIngestionStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIngestionStreamOperationRequest` | `src/AmazonOpensearch/Requests/IngestionStream/CreateIngestionStreamOperationRequest.cs` |
| `XAmzTargetAmazonOpenSearchServiceIngestionStreamApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceIngestionStreamApi.cs` |
| `CreateIngestionStreamError` | `src/AmazonOpensearch/Errors/CreateIngestionStreamError.cs` |

### DeleteIngestionStream

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIngestionStream(DeleteIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteIngestionStreamError>> DeleteIngestionStreamAsResult(DeleteIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIngestionStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIngestionStreamOperationRequest` | `src/AmazonOpensearch/Requests/IngestionStream/DeleteIngestionStreamOperationRequest.cs` |
| `XAmzTargetDeleteIngestionStream` | `src/AmazonOpensearch/Models/Enums/XAmzTargetDeleteIngestionStream.cs` |
| `DeleteIngestionStreamError` | `src/AmazonOpensearch/Errors/DeleteIngestionStreamError.cs` |

### GetIngestionStream

- **Auth**: `options.Sigv4`
- **Signature**: `GetIngestionStream(GetIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetIngestionStreamError>> GetIngestionStreamAsResult(GetIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIngestionStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIngestionStreamOperationRequest` | `src/AmazonOpensearch/Requests/IngestionStream/GetIngestionStreamOperationRequest.cs` |
| `XAmzTargetGetIngestionStream` | `src/AmazonOpensearch/Models/Enums/XAmzTargetGetIngestionStream.cs` |
| `GetIngestionStreamError` | `src/AmazonOpensearch/Errors/GetIngestionStreamError.cs` |

### ListIngestionStreams

- **Auth**: `options.Sigv4`
- **Signature**: `ListIngestionStreams(ListIngestionStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListIngestionStreamsError>> ListIngestionStreamsAsResult(ListIngestionStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIngestionStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIngestionStreamsOperationRequest` | `src/AmazonOpensearch/Requests/IngestionStream/ListIngestionStreamsOperationRequest.cs` |
| `XAmzTargetListIngestionStreams` | `src/AmazonOpensearch/Models/Enums/XAmzTargetListIngestionStreams.cs` |
| `ListIngestionStreamsError` | `src/AmazonOpensearch/Errors/ListIngestionStreamsError.cs` |

