<!-- Generated file — do not edit; regenerated with the SDK. -->

# Domain — operations

Accessor: `client.Domain` · Source: `src/AmazonOpensearch/Api/Domain.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDomainNames

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainNames(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `engineType` ← `EngineType`
- **Returns**: `ListDomainNamesResponse`
- **Result**: `Task<ApiResult<ListDomainNamesResponse, ListDomainNamesError>> ListDomainNamesAsResult(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainNamesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainNamesRequest` | `src/AmazonOpensearch/Requests/Domain/ListDomainNamesRequest.cs` |
| `EngineTypeListDomainNames` | `src/AmazonOpensearch/Models/Enums/EngineTypeListDomainNames.cs` |
| `ListDomainNamesResponse` | `src/AmazonOpensearch/Models/ListDomainNamesResponse.cs` |
| `ListDomainNamesError` | `src/AmazonOpensearch/Errors/ListDomainNamesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |

### ListDomainNames1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainNames1(ListDomainNames1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `engineType` ← `EngineType`
- **Returns**: `EsListDomainNamesResponse`
- **Result**: `Task<ApiResult<EsListDomainNamesResponse, ListDomainNames1Error>> ListDomainNames1AsResult(ListDomainNames1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainNames1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainNames1Request` | `src/AmazonOpensearch/Requests/Domain/ListDomainNames1Request.cs` |
| `EngineTypeListDomainNames` | `src/AmazonOpensearch/Models/Enums/EngineTypeListDomainNames.cs` |
| `EsListDomainNamesResponse` | `src/AmazonOpensearch/Models/EsListDomainNamesResponse.cs` |
| `ListDomainNames1Error` | `src/AmazonOpensearch/Errors/ListDomainNames1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |

### ListDomainsForPackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsForPackage(ListDomainsForPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDomainsForPackageResponse`
- **Result**: `Task<ApiResult<ListDomainsForPackageResponse, ListDomainsForPackageError>> ListDomainsForPackageAsResult(ListDomainsForPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsForPackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsForPackageRequest` | `src/AmazonOpensearch/Requests/Domain/ListDomainsForPackageRequest.cs` |
| `ListDomainsForPackageResponse` | `src/AmazonOpensearch/Models/ListDomainsForPackageResponse.cs` |
| `ListDomainsForPackageError` | `src/AmazonOpensearch/Errors/ListDomainsForPackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDomainsForPackage1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsForPackage1(ListDomainsForPackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsListDomainsForPackageResponse`
- **Result**: `Task<ApiResult<EsListDomainsForPackageResponse, ListDomainsForPackage1Error>> ListDomainsForPackage1AsResult(ListDomainsForPackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsForPackage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsForPackage1Request` | `src/AmazonOpensearch/Requests/Domain/ListDomainsForPackage1Request.cs` |
| `EsListDomainsForPackageResponse` | `src/AmazonOpensearch/Models/EsListDomainsForPackageResponse.cs` |
| `ListDomainsForPackage1Error` | `src/AmazonOpensearch/Errors/ListDomainsForPackage1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListPackagesForDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPackagesForDomain(ListPackagesForDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPackagesForDomainResponse`
- **Result**: `Task<ApiResult<ListPackagesForDomainResponse, ListPackagesForDomainError>> ListPackagesForDomainAsResult(ListPackagesForDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackagesForDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackagesForDomainRequest` | `src/AmazonOpensearch/Requests/Domain/ListPackagesForDomainRequest.cs` |
| `ListPackagesForDomainResponse` | `src/AmazonOpensearch/Models/ListPackagesForDomainResponse.cs` |
| `ListPackagesForDomainError` | `src/AmazonOpensearch/Errors/ListPackagesForDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListPackagesForDomain1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPackagesForDomain1(ListPackagesForDomain1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsListPackagesForDomainResponse`
- **Result**: `Task<ApiResult<EsListPackagesForDomainResponse, ListPackagesForDomain1Error>> ListPackagesForDomain1AsResult(ListPackagesForDomain1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackagesForDomain1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackagesForDomain1Request` | `src/AmazonOpensearch/Requests/Domain/ListPackagesForDomain1Request.cs` |
| `EsListPackagesForDomainResponse` | `src/AmazonOpensearch/Models/EsListPackagesForDomainResponse.cs` |
| `ListPackagesForDomain1Error` | `src/AmazonOpensearch/Errors/ListPackagesForDomain1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

