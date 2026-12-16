<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagsRemoval — operations

Accessor: `client.TagsRemoval` · Source: `src/AmazonOpensearch/Api/TagsRemoval.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RemoveTags

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RemoveTagsError>> RemoveTagsAsResult(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsRequest` | `src/AmazonOpensearch/Requests/TagsRemoval/RemoveTagsRequest.cs` |
| `TagsRemoval202111Request` | `src/AmazonOpensearch/Models/TagsRemoval202111Request.cs` |
| `RemoveTagsError` | `src/AmazonOpensearch/Errors/RemoveTagsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RemoveTags1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags1(RemoveTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RemoveTags1Error>> RemoveTags1AsResult(RemoveTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTags1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTags1Request` | `src/AmazonOpensearch/Requests/TagsRemoval/RemoveTags1Request.cs` |
| `TagsRemoval201511Request` | `src/AmazonOpensearch/Models/TagsRemoval201511Request.cs` |
| `RemoveTags1Error` | `src/AmazonOpensearch/Errors/RemoveTags1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

