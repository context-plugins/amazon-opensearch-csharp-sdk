<!-- Generated file — do not edit; regenerated with the SDK. -->

# Osis — operations

Accessor: `client.Osis` · Source: `src/AmazonOpensearch/Api/Osis.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePipelineResponse`
- **Error**: `ApiException<CreatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipelineRequest` | `src/AmazonOpensearch/Requests/Osis/CreatePipelineRequest.cs` |
| `OsisCreatePipeline202211Request` | `src/AmazonOpensearch/Models/OsisCreatePipeline202211Request.cs` |
| `CreatePipelineResponse` | `src/AmazonOpensearch/Models/CreatePipelineResponse.cs` |
| `CreatePipelineError` | `src/AmazonOpensearch/Errors/CreatePipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### CreatePipelineEndpoint

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipelineEndpoint(CreatePipelineEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePipelineEndpointResponse`
- **Error**: `ApiException<CreatePipelineEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipelineEndpointRequest` | `src/AmazonOpensearch/Requests/Osis/CreatePipelineEndpointRequest.cs` |
| `OsisCreatePipelineEndpoint202211Request` | `src/AmazonOpensearch/Models/OsisCreatePipelineEndpoint202211Request.cs` |
| `CreatePipelineEndpointResponse` | `src/AmazonOpensearch/Models/CreatePipelineEndpointResponse.cs` |
| `CreatePipelineEndpointError` | `src/AmazonOpensearch/Errors/CreatePipelineEndpointError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### DeletePipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisConflictException([NotNullWhen(true)] out OsisConflictException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipelineRequest` | `src/AmazonOpensearch/Requests/Osis/DeletePipelineRequest.cs` |
| `DeletePipelineError` | `src/AmazonOpensearch/Errors/DeletePipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisConflictException` | `src/AmazonOpensearch/Models/OsisConflictException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### DeletePipelineEndpoint

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipelineEndpoint(DeletePipelineEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePipelineEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipelineEndpointRequest` | `src/AmazonOpensearch/Requests/Osis/DeletePipelineEndpointRequest.cs` |
| `DeletePipelineEndpointError` | `src/AmazonOpensearch/Errors/DeletePipelineEndpointError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### DeleteResourcePolicy

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyRequest` | `src/AmazonOpensearch/Requests/Osis/DeleteResourcePolicyRequest.cs` |
| `DeleteResourcePolicyError` | `src/AmazonOpensearch/Errors/DeleteResourcePolicyError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### GetPipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPipeline(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `GetPipelineResponse`
- **Error**: `ApiException<GetPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineRequest` | `src/AmazonOpensearch/Requests/Osis/GetPipelineRequest.cs` |
| `GetPipelineResponse` | `src/AmazonOpensearch/Models/GetPipelineResponse.cs` |
| `GetPipelineError` | `src/AmazonOpensearch/Errors/GetPipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### GetPipelineBlueprint

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineBlueprint(GetPipelineBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BlueprintName`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `GetPipelineBlueprintResponse`
- **Error**: `ApiException<GetPipelineBlueprintError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineBlueprintRequest` | `src/AmazonOpensearch/Requests/Osis/GetPipelineBlueprintRequest.cs` |
| `GetPipelineBlueprintResponse` | `src/AmazonOpensearch/Models/GetPipelineBlueprintResponse.cs` |
| `GetPipelineBlueprintError` | `src/AmazonOpensearch/Errors/GetPipelineBlueprintError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### GetPipelineChangeProgress

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineChangeProgress(GetPipelineChangeProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `GetPipelineChangeProgressResponse`
- **Error**: `ApiException<GetPipelineChangeProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineChangeProgressRequest` | `src/AmazonOpensearch/Requests/Osis/GetPipelineChangeProgressRequest.cs` |
| `GetPipelineChangeProgressResponse` | `src/AmazonOpensearch/Models/GetPipelineChangeProgressResponse.cs` |
| `GetPipelineChangeProgressError` | `src/AmazonOpensearch/Errors/GetPipelineChangeProgressError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### GetResourcePolicy

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `GetResourcePolicyResponse`
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyRequest` | `src/AmazonOpensearch/Requests/Osis/GetResourcePolicyRequest.cs` |
| `GetResourcePolicyResponse` | `src/AmazonOpensearch/Models/GetResourcePolicyResponse.cs` |
| `GetResourcePolicyError` | `src/AmazonOpensearch/Errors/GetResourcePolicyError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ListPipelineBlueprints

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelineBlueprints(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListPipelineBlueprintsResponse`
- **Error**: `ApiException<ListPipelineBlueprintsError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisInvalidPaginationTokenException([NotNullWhen(true)] out OsisInvalidPaginationTokenException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelineBlueprintsResponse` | `src/AmazonOpensearch/Models/ListPipelineBlueprintsResponse.cs` |
| `ListPipelineBlueprintsError` | `src/AmazonOpensearch/Errors/ListPipelineBlueprintsError.cs` |
| `OsisInvalidPaginationTokenException` | `src/AmazonOpensearch/Models/OsisInvalidPaginationTokenException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ListPipelineEndpointConnections

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelineEndpointConnections(ListPipelineEndpointConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPipelineEndpointConnectionsResponse`
- **Error**: `ApiException<ListPipelineEndpointConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelineEndpointConnectionsRequest` | `src/AmazonOpensearch/Requests/Osis/ListPipelineEndpointConnectionsRequest.cs` |
| `ListPipelineEndpointConnectionsResponse` | `src/AmazonOpensearch/Models/ListPipelineEndpointConnectionsResponse.cs` |
| `ListPipelineEndpointConnectionsError` | `src/AmazonOpensearch/Errors/ListPipelineEndpointConnectionsError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ListPipelineEndpoints

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelineEndpoints(ListPipelineEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPipelineEndpointsResponse`
- **Error**: `ApiException<ListPipelineEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelineEndpointsRequest` | `src/AmazonOpensearch/Requests/Osis/ListPipelineEndpointsRequest.cs` |
| `ListPipelineEndpointsResponse` | `src/AmazonOpensearch/Models/ListPipelineEndpointsResponse.cs` |
| `ListPipelineEndpointsError` | `src/AmazonOpensearch/Errors/ListPipelineEndpointsError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ListPipelines

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPipelinesResponse`
- **Error**: `ApiException<ListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisInvalidPaginationTokenException([NotNullWhen(true)] out OsisInvalidPaginationTokenException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelinesRequest` | `src/AmazonOpensearch/Requests/Osis/ListPipelinesRequest.cs` |
| `ListPipelinesResponse` | `src/AmazonOpensearch/Models/ListPipelinesResponse.cs` |
| `ListPipelinesError` | `src/AmazonOpensearch/Errors/ListPipelinesError.cs` |
| `OsisInvalidPaginationTokenException` | `src/AmazonOpensearch/Models/OsisInvalidPaginationTokenException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ListTagsForResource

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `OsisListTagsForResourceResponse`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonOpensearch/Requests/Osis/ListTagsForResourceOperationRequest.cs` |
| `OsisListTagsForResourceResponse` | `src/AmazonOpensearch/Models/OsisListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonOpensearch/Errors/ListTagsForResourceError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### PutResourcePolicy

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `PutResourcePolicyResponse`
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyRequest` | `src/AmazonOpensearch/Requests/Osis/PutResourcePolicyRequest.cs` |
| `OsisResourcePolicy202211Request` | `src/AmazonOpensearch/Models/OsisResourcePolicy202211Request.cs` |
| `PutResourcePolicyResponse` | `src/AmazonOpensearch/Models/PutResourcePolicyResponse.cs` |
| `PutResourcePolicyError` | `src/AmazonOpensearch/Errors/PutResourcePolicyError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### RevokePipelineEndpointConnections

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokePipelineEndpointConnections(RevokePipelineEndpointConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RevokePipelineEndpointConnectionsResponse`
- **Error**: `ApiException<RevokePipelineEndpointConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokePipelineEndpointConnectionsRequest` | `src/AmazonOpensearch/Requests/Osis/RevokePipelineEndpointConnectionsRequest.cs` |
| `OsisRevokePipelineEndpointConnections202211Request` | `src/AmazonOpensearch/Models/OsisRevokePipelineEndpointConnections202211Request.cs` |
| `RevokePipelineEndpointConnectionsResponse` | `src/AmazonOpensearch/Models/RevokePipelineEndpointConnectionsResponse.cs` |
| `RevokePipelineEndpointConnectionsError` | `src/AmazonOpensearch/Errors/RevokePipelineEndpointConnectionsError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### StartPipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartPipeline(StartPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `StartPipelineResponse`
- **Error**: `ApiException<StartPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisConflictException([NotNullWhen(true)] out OsisConflictException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPipelineRequest` | `src/AmazonOpensearch/Requests/Osis/StartPipelineRequest.cs` |
| `StartPipelineResponse` | `src/AmazonOpensearch/Models/StartPipelineResponse.cs` |
| `StartPipelineError` | `src/AmazonOpensearch/Errors/StartPipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisConflictException` | `src/AmazonOpensearch/Models/OsisConflictException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### StopPipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `StopPipeline(StopPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `StopPipelineResponse`
- **Error**: `ApiException<StopPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisConflictException([NotNullWhen(true)] out OsisConflictException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopPipelineRequest` | `src/AmazonOpensearch/Requests/Osis/StopPipelineRequest.cs` |
| `StopPipelineResponse` | `src/AmazonOpensearch/Models/StopPipelineResponse.cs` |
| `StopPipelineError` | `src/AmazonOpensearch/Errors/StopPipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisConflictException` | `src/AmazonOpensearch/Models/OsisConflictException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### TagResource2

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonOpensearch/Requests/Osis/TagResource2Request.cs` |
| `OsisTagResource202211Request` | `src/AmazonOpensearch/Models/OsisTagResource202211Request.cs` |
| `TagResource2Error` | `src/AmazonOpensearch/Errors/TagResource2Error.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### UntagResource2

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Arn`
- **Query params (wire ← C#)**: `arn` ← `Arn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource2Request` | `src/AmazonOpensearch/Requests/Osis/UntagResource2Request.cs` |
| `OsisUntagResource202211Request` | `src/AmazonOpensearch/Models/OsisUntagResource202211Request.cs` |
| `UntagResource2Error` | `src/AmazonOpensearch/Errors/UntagResource2Error.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### UpdatePipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PipelineName`
- **Returns**: `UpdatePipelineResponse`
- **Error**: `ApiException<UpdatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisResourceNotFoundException([NotNullWhen(true)] out OsisResourceNotFoundException? value)` [404] · `TryGetOsisConflictException([NotNullWhen(true)] out OsisConflictException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePipelineRequest` | `src/AmazonOpensearch/Requests/Osis/UpdatePipelineRequest.cs` |
| `OsisUpdatePipeline202211Request` | `src/AmazonOpensearch/Models/OsisUpdatePipeline202211Request.cs` |
| `UpdatePipelineResponse` | `src/AmazonOpensearch/Models/UpdatePipelineResponse.cs` |
| `UpdatePipelineError` | `src/AmazonOpensearch/Errors/UpdatePipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisResourceNotFoundException` | `src/AmazonOpensearch/Models/OsisResourceNotFoundException.cs` |
| `OsisConflictException` | `src/AmazonOpensearch/Models/OsisConflictException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

### ValidatePipeline

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ValidatePipeline(ValidatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ValidatePipelineResponse`
- **Error**: `ApiException<ValidatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetOsisValidationException([NotNullWhen(true)] out OsisValidationException? value)` [400] · `TryGetOsisAccessDeniedException([NotNullWhen(true)] out OsisAccessDeniedException? value)` [403] · `TryGetOsisDisabledOperationException([NotNullWhen(true)] out OsisDisabledOperationException? value)` [409] · `TryGetOsisInternalException([NotNullWhen(true)] out OsisInternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidatePipelineRequest` | `src/AmazonOpensearch/Requests/Osis/ValidatePipelineRequest.cs` |
| `OsisValidatePipeline202211Request` | `src/AmazonOpensearch/Models/OsisValidatePipeline202211Request.cs` |
| `ValidatePipelineResponse` | `src/AmazonOpensearch/Models/ValidatePipelineResponse.cs` |
| `ValidatePipelineError` | `src/AmazonOpensearch/Errors/ValidatePipelineError.cs` |
| `OsisValidationException` | `src/AmazonOpensearch/Models/OsisValidationException.cs` |
| `OsisAccessDeniedException` | `src/AmazonOpensearch/Models/OsisAccessDeniedException.cs` |
| `OsisDisabledOperationException` | `src/AmazonOpensearch/Models/OsisDisabledOperationException.cs` |
| `OsisInternalException` | `src/AmazonOpensearch/Models/OsisInternalException.cs` |

