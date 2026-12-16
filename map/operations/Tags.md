<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonOpensearch/Api/Tags.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTags

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AddTagsError>> AddTagsAsResult(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsRequest` | `src/AmazonOpensearch/Requests/Tags/AddTagsRequest.cs` |
| `Tags202111Request` | `src/AmazonOpensearch/Models/Tags202111Request.cs` |
| `AddTagsError` | `src/AmazonOpensearch/Errors/AddTagsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `LimitExceededException` | `src/AmazonOpensearch/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### AddTags1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddTags1(AddTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, AddTags1Error>> AddTags1AsResult(AddTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTags1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTags1Request` | `src/AmazonOpensearch/Requests/Tags/AddTags1Request.cs` |
| `Tags201511Request` | `src/AmazonOpensearch/Models/Tags201511Request.cs` |
| `AddTags1Error` | `src/AmazonOpensearch/Errors/AddTags1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `LimitExceededException` | `src/AmazonOpensearch/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListTags

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTags(ListTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `ListTagsResponse`
- **Result**: `Task<ApiResult<ListTagsResponse, ListTagsError>> ListTagsAsResult(ListTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsRequest` | `src/AmazonOpensearch/Requests/Tags/ListTagsRequest.cs` |
| `ListTagsResponse` | `src/AmazonOpensearch/Models/ListTagsResponse.cs` |
| `ListTagsError` | `src/AmazonOpensearch/Errors/ListTagsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListTags1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTags1(ListTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `EsListTagsResponse`
- **Result**: `Task<ApiResult<EsListTagsResponse, ListTags1Error>> ListTags1AsResult(ListTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTags1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTags1Request` | `src/AmazonOpensearch/Requests/Tags/ListTags1Request.cs` |
| `EsListTagsResponse` | `src/AmazonOpensearch/Models/EsListTagsResponse.cs` |
| `ListTags1Error` | `src/AmazonOpensearch/Errors/ListTags1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListTagsForResource2

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResource2Error>> ListTagsForResource2AsResult(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource2Request` | `src/AmazonOpensearch/Requests/Tags/ListTagsForResource2Request.cs` |
| `XAmzTargetAmazonOpenSearchServiceTagsApi` | `src/AmazonOpensearch/Models/Enums/XAmzTargetAmazonOpenSearchServiceTagsApi.cs` |
| `ListTagsForResource2Error` | `src/AmazonOpensearch/Errors/ListTagsForResource2Error.cs` |

