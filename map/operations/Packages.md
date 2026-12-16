<!-- Generated file — do not edit; regenerated with the SDK. -->

# Packages — operations

Accessor: `client.Packages` · Source: `src/AmazonOpensearch/Api/Packages.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociatePackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociatePackage(AssociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`, `DomainName`
- **Returns**: `AssociatePackageResponse`
- **Result**: `Task<ApiResult<AssociatePackageResponse, AssociatePackageError>> AssociatePackageAsResult(AssociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociatePackageRequest` | `src/AmazonOpensearch/Requests/Packages/AssociatePackageRequest.cs` |
| `PackagesAssociate202111Request` | `src/AmazonOpensearch/Models/PackagesAssociate202111Request.cs` |
| `AssociatePackageResponse` | `src/AmazonOpensearch/Models/AssociatePackageResponse.cs` |
| `AssociatePackageError` | `src/AmazonOpensearch/Errors/AssociatePackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### AssociatePackageAmazonOpenSearchServicePackagesApi

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociatePackageAmazonOpenSearchServicePackagesApi(AssociatePackageAmazonOpenSearchServicePackagesApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`, `DomainName`
- **Returns**: `AssociatePackageResponse`
- **Result**: `Task<ApiResult<AssociatePackageResponse, AssociatePackageAmazonOpenSearchServicePackagesApiError>> AssociatePackageAmazonOpenSearchServicePackagesApiAsResult(AssociatePackageAmazonOpenSearchServicePackagesApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociatePackageAmazonOpenSearchServicePackagesApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociatePackageAmazonOpenSearchServicePackagesApiRequest` | `src/AmazonOpensearch/Requests/Packages/AssociatePackageAmazonOpenSearchServicePackagesApiRequest.cs` |
| `AssociatePackageResponse` | `src/AmazonOpensearch/Models/AssociatePackageResponse.cs` |
| `AssociatePackageAmazonOpenSearchServicePackagesApiError` | `src/AmazonOpensearch/Errors/AssociatePackageAmazonOpenSearchServicePackagesApiError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### AssociatePackages

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociatePackages(AssociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AssociatePackagesResponse`
- **Result**: `Task<ApiResult<AssociatePackagesResponse, AssociatePackagesError>> AssociatePackagesAsResult(AssociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociatePackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociatePackagesRequest` | `src/AmazonOpensearch/Requests/Packages/AssociatePackagesRequest.cs` |
| `PackagesAssociateMultiple202111Request` | `src/AmazonOpensearch/Models/PackagesAssociateMultiple202111Request.cs` |
| `AssociatePackagesResponse` | `src/AmazonOpensearch/Models/AssociatePackagesResponse.cs` |
| `AssociatePackagesError` | `src/AmazonOpensearch/Errors/AssociatePackagesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreatePackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePackage(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePackageResponse`
- **Result**: `Task<ApiResult<CreatePackageResponse, CreatePackageError>> CreatePackageAsResult(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePackageRequest` | `src/AmazonOpensearch/Requests/Packages/CreatePackageRequest.cs` |
| `Packages202111Request` | `src/AmazonOpensearch/Models/Packages202111Request.cs` |
| `CreatePackageResponse` | `src/AmazonOpensearch/Models/CreatePackageResponse.cs` |
| `CreatePackageError` | `src/AmazonOpensearch/Errors/CreatePackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreatePackage1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePackage1(CreatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreatePackageResponse`
- **Result**: `Task<ApiResult<CreatePackageResponse, CreatePackage1Error>> CreatePackage1AsResult(CreatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePackage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePackage1Request` | `src/AmazonOpensearch/Requests/Packages/CreatePackage1Request.cs` |
| `Packages201511Request` | `src/AmazonOpensearch/Models/Packages201511Request.cs` |
| `CreatePackageResponse` | `src/AmazonOpensearch/Models/CreatePackageResponse.cs` |
| `CreatePackage1Error` | `src/AmazonOpensearch/Errors/CreatePackage1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeletePackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePackage(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Returns**: `DeletePackageResponse`
- **Result**: `Task<ApiResult<DeletePackageResponse, DeletePackageError>> DeletePackageAsResult(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePackageRequest` | `src/AmazonOpensearch/Requests/Packages/DeletePackageRequest.cs` |
| `DeletePackageResponse` | `src/AmazonOpensearch/Models/DeletePackageResponse.cs` |
| `DeletePackageError` | `src/AmazonOpensearch/Errors/DeletePackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeletePackage1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeletePackage1(DeletePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Returns**: `DeletePackageResponse`
- **Result**: `Task<ApiResult<DeletePackageResponse, DeletePackage1Error>> DeletePackage1AsResult(DeletePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePackage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePackage1Request` | `src/AmazonOpensearch/Requests/Packages/DeletePackage1Request.cs` |
| `DeletePackageResponse` | `src/AmazonOpensearch/Models/DeletePackageResponse.cs` |
| `DeletePackage1Error` | `src/AmazonOpensearch/Errors/DeletePackage1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribePackages

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribePackages(DescribePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribePackagesResponse`
- **Result**: `Task<ApiResult<DescribePackagesResponse, DescribePackagesError>> DescribePackagesAsResult(DescribePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePackagesRequest` | `src/AmazonOpensearch/Requests/Packages/DescribePackagesRequest.cs` |
| `PackagesDescribe202111Request` | `src/AmazonOpensearch/Models/PackagesDescribe202111Request.cs` |
| `DescribePackagesResponse` | `src/AmazonOpensearch/Models/DescribePackagesResponse.cs` |
| `DescribePackagesError` | `src/AmazonOpensearch/Errors/DescribePackagesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribePackages1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribePackages1(DescribePackages1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EsDescribePackagesResponse`
- **Result**: `Task<ApiResult<EsDescribePackagesResponse, DescribePackages1Error>> DescribePackages1AsResult(DescribePackages1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePackages1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePackages1Request` | `src/AmazonOpensearch/Requests/Packages/DescribePackages1Request.cs` |
| `PackagesDescribe201511Request` | `src/AmazonOpensearch/Models/PackagesDescribe201511Request.cs` |
| `EsDescribePackagesResponse` | `src/AmazonOpensearch/Models/EsDescribePackagesResponse.cs` |
| `DescribePackages1Error` | `src/AmazonOpensearch/Errors/DescribePackages1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DissociatePackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DissociatePackage(DissociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`, `DomainName`
- **Returns**: `DissociatePackageResponse`
- **Result**: `Task<ApiResult<DissociatePackageResponse, DissociatePackageError>> DissociatePackageAsResult(DissociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DissociatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DissociatePackageRequest` | `src/AmazonOpensearch/Requests/Packages/DissociatePackageRequest.cs` |
| `DissociatePackageResponse` | `src/AmazonOpensearch/Models/DissociatePackageResponse.cs` |
| `DissociatePackageError` | `src/AmazonOpensearch/Errors/DissociatePackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DissociatePackage1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DissociatePackage1(DissociatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`, `DomainName`
- **Returns**: `DissociatePackageResponse`
- **Result**: `Task<ApiResult<DissociatePackageResponse, DissociatePackage1Error>> DissociatePackage1AsResult(DissociatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DissociatePackage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DissociatePackage1Request` | `src/AmazonOpensearch/Requests/Packages/DissociatePackage1Request.cs` |
| `DissociatePackageResponse` | `src/AmazonOpensearch/Models/DissociatePackageResponse.cs` |
| `DissociatePackage1Error` | `src/AmazonOpensearch/Errors/DissociatePackage1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DissociatePackages

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DissociatePackages(DissociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DissociatePackagesResponse`
- **Result**: `Task<ApiResult<DissociatePackagesResponse, DissociatePackagesError>> DissociatePackagesAsResult(DissociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DissociatePackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DissociatePackagesRequest` | `src/AmazonOpensearch/Requests/Packages/DissociatePackagesRequest.cs` |
| `PackagesDissociateMultiple202111Request` | `src/AmazonOpensearch/Models/PackagesDissociateMultiple202111Request.cs` |
| `DissociatePackagesResponse` | `src/AmazonOpensearch/Models/DissociatePackagesResponse.cs` |
| `DissociatePackagesError` | `src/AmazonOpensearch/Errors/DissociatePackagesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetPackageVersionHistory12

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageVersionHistory12(GetPackageVersionHistory12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsGetPackageVersionHistoryResponse`
- **Result**: `Task<ApiResult<EsGetPackageVersionHistoryResponse, GetPackageVersionHistory12Error>> GetPackageVersionHistory12AsResult(GetPackageVersionHistory12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageVersionHistory12Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageVersionHistory12Request` | `src/AmazonOpensearch/Requests/Packages/GetPackageVersionHistory12Request.cs` |
| `EsGetPackageVersionHistoryResponse` | `src/AmazonOpensearch/Models/EsGetPackageVersionHistoryResponse.cs` |
| `GetPackageVersionHistory12Error` | `src/AmazonOpensearch/Errors/GetPackageVersionHistory12Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetPackageVersionHistory2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPackageVersionHistory2(GetPackageVersionHistory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetPackageVersionHistoryResponse`
- **Result**: `Task<ApiResult<GetPackageVersionHistoryResponse, GetPackageVersionHistory2Error>> GetPackageVersionHistory2AsResult(GetPackageVersionHistory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPackageVersionHistory2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPackageVersionHistory2Request` | `src/AmazonOpensearch/Requests/Packages/GetPackageVersionHistory2Request.cs` |
| `GetPackageVersionHistoryResponse` | `src/AmazonOpensearch/Models/GetPackageVersionHistoryResponse.cs` |
| `GetPackageVersionHistory2Error` | `src/AmazonOpensearch/Errors/GetPackageVersionHistory2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDomainsForPackage12

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsForPackage12(ListDomainsForPackage12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsListDomainsForPackageResponse`
- **Result**: `Task<ApiResult<EsListDomainsForPackageResponse, ListDomainsForPackage12Error>> ListDomainsForPackage12AsResult(ListDomainsForPackage12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsForPackage12Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsForPackage12Request` | `src/AmazonOpensearch/Requests/Packages/ListDomainsForPackage12Request.cs` |
| `EsListDomainsForPackageResponse` | `src/AmazonOpensearch/Models/EsListDomainsForPackageResponse.cs` |
| `ListDomainsForPackage12Error` | `src/AmazonOpensearch/Errors/ListDomainsForPackage12Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListDomainsForPackage2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainsForPackage2(ListDomainsForPackage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PackageId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDomainsForPackageResponse`
- **Result**: `Task<ApiResult<ListDomainsForPackageResponse, ListDomainsForPackage2Error>> ListDomainsForPackage2AsResult(ListDomainsForPackage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDomainsForPackage2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainsForPackage2Request` | `src/AmazonOpensearch/Requests/Packages/ListDomainsForPackage2Request.cs` |
| `ListDomainsForPackageResponse` | `src/AmazonOpensearch/Models/ListDomainsForPackageResponse.cs` |
| `ListDomainsForPackage2Error` | `src/AmazonOpensearch/Errors/ListDomainsForPackage2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListPackagesForDomain12

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPackagesForDomain12(ListPackagesForDomain12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsListPackagesForDomainResponse`
- **Result**: `Task<ApiResult<EsListPackagesForDomainResponse, ListPackagesForDomain12Error>> ListPackagesForDomain12AsResult(ListPackagesForDomain12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackagesForDomain12Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackagesForDomain12Request` | `src/AmazonOpensearch/Requests/Packages/ListPackagesForDomain12Request.cs` |
| `EsListPackagesForDomainResponse` | `src/AmazonOpensearch/Models/EsListPackagesForDomainResponse.cs` |
| `ListPackagesForDomain12Error` | `src/AmazonOpensearch/Errors/ListPackagesForDomain12Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListPackagesForDomain2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListPackagesForDomain2(ListPackagesForDomain2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListPackagesForDomainResponse`
- **Result**: `Task<ApiResult<ListPackagesForDomainResponse, ListPackagesForDomain2Error>> ListPackagesForDomain2AsResult(ListPackagesForDomain2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPackagesForDomain2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPackagesForDomain2Request` | `src/AmazonOpensearch/Requests/Packages/ListPackagesForDomain2Request.cs` |
| `ListPackagesForDomainResponse` | `src/AmazonOpensearch/Models/ListPackagesForDomainResponse.cs` |
| `ListPackagesForDomain2Error` | `src/AmazonOpensearch/Errors/ListPackagesForDomain2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdatePackage

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackage(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdatePackageResponse`
- **Result**: `Task<ApiResult<UpdatePackageResponse, UpdatePackageError>> UpdatePackageAsResult(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackageError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackageRequest` | `src/AmazonOpensearch/Requests/Packages/UpdatePackageRequest.cs` |
| `PackagesUpdate202111Request` | `src/AmazonOpensearch/Models/PackagesUpdate202111Request.cs` |
| `UpdatePackageResponse` | `src/AmazonOpensearch/Models/UpdatePackageResponse.cs` |
| `UpdatePackageError` | `src/AmazonOpensearch/Errors/UpdatePackageError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `LimitExceededException` | `src/AmazonOpensearch/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdatePackage1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackage1(UpdatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdatePackageResponse`
- **Result**: `Task<ApiResult<UpdatePackageResponse, UpdatePackage1Error>> UpdatePackage1AsResult(UpdatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackage1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetLimitExceededException([NotNullWhen(true)] out LimitExceededException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackage1Request` | `src/AmazonOpensearch/Requests/Packages/UpdatePackage1Request.cs` |
| `PackagesUpdate201511Request` | `src/AmazonOpensearch/Models/PackagesUpdate201511Request.cs` |
| `UpdatePackageResponse` | `src/AmazonOpensearch/Models/UpdatePackageResponse.cs` |
| `UpdatePackage1Error` | `src/AmazonOpensearch/Errors/UpdatePackage1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `AccessDeniedException` | `src/AmazonOpensearch/Models/AccessDeniedException.cs` |
| `LimitExceededException` | `src/AmazonOpensearch/Models/LimitExceededException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdatePackageScope

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePackageScope(UpdatePackageScopeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdatePackageScopeResponse`
- **Result**: `Task<ApiResult<UpdatePackageScopeResponse, UpdatePackageScopeError>> UpdatePackageScopeAsResult(UpdatePackageScopeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePackageScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePackageScopeRequest` | `src/AmazonOpensearch/Requests/Packages/UpdatePackageScopeRequest.cs` |
| `PackagesUpdateScope202111Request` | `src/AmazonOpensearch/Models/PackagesUpdateScope202111Request.cs` |
| `UpdatePackageScopeResponse` | `src/AmazonOpensearch/Models/UpdatePackageScopeResponse.cs` |
| `UpdatePackageScopeError` | `src/AmazonOpensearch/Errors/UpdatePackageScopeError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

