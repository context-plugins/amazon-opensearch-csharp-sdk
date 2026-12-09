<!-- Generated file — do not edit; regenerated with the SDK. -->

# Es — operations

Accessor: `client.Es` · Source: `src/AmazonOpensearch/Api/Es.cs` · 45 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptInboundCrossClusterSearchConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AcceptInboundCrossClusterSearchConnection(AcceptInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `AcceptInboundCrossClusterSearchConnectionResponse`
- **Error**: `ApiException<AcceptInboundCrossClusterSearchConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptInboundCrossClusterSearchConnectionRequest` | `src/AmazonOpensearch/Requests/Es/AcceptInboundCrossClusterSearchConnectionRequest.cs` |
| `AcceptInboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/AcceptInboundCrossClusterSearchConnectionResponse.cs` |
| `AcceptInboundCrossClusterSearchConnectionError` | `src/AmazonOpensearch/Errors/AcceptInboundCrossClusterSearchConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### AuthorizeVpcEndpointAccess

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AuthorizeVpcEndpointAccess(AuthorizeVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AuthorizeVpcEndpointAccessResponse`
- **Error**: `ApiException<AuthorizeVpcEndpointAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeVpcEndpointAccessRequest` | `src/AmazonOpensearch/Requests/Es/AuthorizeVpcEndpointAccessRequest.cs` |
| `OpensearchDomainAuthorizeVpcEndpointAccess202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainAuthorizeVpcEndpointAccess202111Request.cs` |
| `AuthorizeVpcEndpointAccessResponse` | `src/AmazonOpensearch/Models/AuthorizeVpcEndpointAccessResponse.cs` |
| `AuthorizeVpcEndpointAccessError` | `src/AmazonOpensearch/Errors/AuthorizeVpcEndpointAccessError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### AuthorizeVpcEndpointAccess1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AuthorizeVpcEndpointAccess1(AuthorizeVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `AuthorizeVpcEndpointAccessResponse`
- **Error**: `ApiException<AuthorizeVpcEndpointAccess1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeVpcEndpointAccess1Request` | `src/AmazonOpensearch/Requests/Es/AuthorizeVpcEndpointAccess1Request.cs` |
| `EsDomainAuthorizeVpcEndpointAccess201511Request` | `src/AmazonOpensearch/Models/EsDomainAuthorizeVpcEndpointAccess201511Request.cs` |
| `AuthorizeVpcEndpointAccessResponse` | `src/AmazonOpensearch/Models/AuthorizeVpcEndpointAccessResponse.cs` |
| `AuthorizeVpcEndpointAccess1Error` | `src/AmazonOpensearch/Errors/AuthorizeVpcEndpointAccess1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CancelElasticsearchServiceSoftwareUpdate

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelElasticsearchServiceSoftwareUpdate(CancelElasticsearchServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CancelElasticsearchServiceSoftwareUpdateResponse`
- **Error**: `ApiException<CancelElasticsearchServiceSoftwareUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelElasticsearchServiceSoftwareUpdateRequest` | `src/AmazonOpensearch/Requests/Es/CancelElasticsearchServiceSoftwareUpdateRequest.cs` |
| `EsServiceSoftwareUpdateCancel201511Request` | `src/AmazonOpensearch/Models/EsServiceSoftwareUpdateCancel201511Request.cs` |
| `CancelElasticsearchServiceSoftwareUpdateResponse` | `src/AmazonOpensearch/Models/CancelElasticsearchServiceSoftwareUpdateResponse.cs` |
| `CancelElasticsearchServiceSoftwareUpdateError` | `src/AmazonOpensearch/Errors/CancelElasticsearchServiceSoftwareUpdateError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateElasticsearchDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateElasticsearchDomain(CreateElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateElasticsearchDomainResponse`
- **Error**: `ApiException<CreateElasticsearchDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateElasticsearchDomainRequest` | `src/AmazonOpensearch/Requests/Es/CreateElasticsearchDomainRequest.cs` |
| `EsDomain201511Request` | `src/AmazonOpensearch/Models/EsDomain201511Request.cs` |
| `CreateElasticsearchDomainResponse` | `src/AmazonOpensearch/Models/CreateElasticsearchDomainResponse.cs` |
| `CreateElasticsearchDomainError` | `src/AmazonOpensearch/Errors/CreateElasticsearchDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateOutboundCrossClusterSearchConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateOutboundCrossClusterSearchConnection(CreateOutboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateOutboundCrossClusterSearchConnectionResponse`
- **Error**: `ApiException<CreateOutboundCrossClusterSearchConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOutboundCrossClusterSearchConnectionRequest` | `src/AmazonOpensearch/Requests/Es/CreateOutboundCrossClusterSearchConnectionRequest.cs` |
| `EsCcsOutboundConnection201511Request` | `src/AmazonOpensearch/Models/EsCcsOutboundConnection201511Request.cs` |
| `CreateOutboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/CreateOutboundCrossClusterSearchConnectionResponse.cs` |
| `CreateOutboundCrossClusterSearchConnectionError` | `src/AmazonOpensearch/Errors/CreateOutboundCrossClusterSearchConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### CreateVpcEndpoint

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEndpoint(CreateVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVpcEndpointResponse`
- **Error**: `ApiException<CreateVpcEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVpcEndpointRequest` | `src/AmazonOpensearch/Requests/Es/CreateVpcEndpointRequest.cs` |
| `EsVpcEndpoints201511Request` | `src/AmazonOpensearch/Models/EsVpcEndpoints201511Request.cs` |
| `CreateVpcEndpointResponse` | `src/AmazonOpensearch/Models/CreateVpcEndpointResponse.cs` |
| `CreateVpcEndpointError` | `src/AmazonOpensearch/Errors/CreateVpcEndpointError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteElasticsearchDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteElasticsearchDomain(DeleteElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DeleteElasticsearchDomainResponse`
- **Error**: `ApiException<DeleteElasticsearchDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteElasticsearchDomainRequest` | `src/AmazonOpensearch/Requests/Es/DeleteElasticsearchDomainRequest.cs` |
| `DeleteElasticsearchDomainResponse` | `src/AmazonOpensearch/Models/DeleteElasticsearchDomainResponse.cs` |
| `DeleteElasticsearchDomainError` | `src/AmazonOpensearch/Errors/DeleteElasticsearchDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteElasticsearchServiceRole

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteElasticsearchServiceRole(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<DeleteElasticsearchServiceRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteElasticsearchServiceRoleError` | `src/AmazonOpensearch/Errors/DeleteElasticsearchServiceRoleError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DeleteInboundCrossClusterSearchConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInboundCrossClusterSearchConnection(DeleteInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `DeleteInboundCrossClusterSearchConnectionResponse`
- **Error**: `ApiException<DeleteInboundCrossClusterSearchConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInboundCrossClusterSearchConnectionRequest` | `src/AmazonOpensearch/Requests/Es/DeleteInboundCrossClusterSearchConnectionRequest.cs` |
| `DeleteInboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/DeleteInboundCrossClusterSearchConnectionResponse.cs` |
| `DeleteInboundCrossClusterSearchConnectionError` | `src/AmazonOpensearch/Errors/DeleteInboundCrossClusterSearchConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DeleteOutboundCrossClusterSearchConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOutboundCrossClusterSearchConnection(DeleteOutboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `DeleteOutboundCrossClusterSearchConnectionResponse`
- **Error**: `ApiException<DeleteOutboundCrossClusterSearchConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOutboundCrossClusterSearchConnectionRequest` | `src/AmazonOpensearch/Requests/Es/DeleteOutboundCrossClusterSearchConnectionRequest.cs` |
| `DeleteOutboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/DeleteOutboundCrossClusterSearchConnectionResponse.cs` |
| `DeleteOutboundCrossClusterSearchConnectionError` | `src/AmazonOpensearch/Errors/DeleteOutboundCrossClusterSearchConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DeleteVpcEndpoint

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEndpoint(DeleteVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VpcEndpointId`
- **Returns**: `DeleteVpcEndpointResponse`
- **Error**: `ApiException<DeleteVpcEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVpcEndpointRequest` | `src/AmazonOpensearch/Requests/Es/DeleteVpcEndpointRequest.cs` |
| `DeleteVpcEndpointResponse` | `src/AmazonOpensearch/Models/DeleteVpcEndpointResponse.cs` |
| `DeleteVpcEndpointError` | `src/AmazonOpensearch/Errors/DeleteVpcEndpointError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainAutoTunes

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainAutoTunes(DescribeDomainAutoTunesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeDomainAutoTunesResponse`
- **Error**: `ApiException<DescribeDomainAutoTunesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainAutoTunesRequest` | `src/AmazonOpensearch/Requests/Es/DescribeDomainAutoTunesRequest.cs` |
| `DescribeDomainAutoTunesResponse` | `src/AmazonOpensearch/Models/DescribeDomainAutoTunesResponse.cs` |
| `DescribeDomainAutoTunesError` | `src/AmazonOpensearch/Errors/DescribeDomainAutoTunesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainAutoTunes1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainAutoTunes1(DescribeDomainAutoTunes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsDescribeDomainAutoTunesResponse`
- **Error**: `ApiException<DescribeDomainAutoTunes1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainAutoTunes1Request` | `src/AmazonOpensearch/Requests/Es/DescribeDomainAutoTunes1Request.cs` |
| `EsDescribeDomainAutoTunesResponse` | `src/AmazonOpensearch/Models/EsDescribeDomainAutoTunesResponse.cs` |
| `DescribeDomainAutoTunes1Error` | `src/AmazonOpensearch/Errors/DescribeDomainAutoTunes1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainChangeProgress

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainChangeProgress(DescribeDomainChangeProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `changeid` ← `Changeid`
- **Returns**: `DescribeDomainChangeProgressResponse`
- **Error**: `ApiException<DescribeDomainChangeProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainChangeProgressRequest` | `src/AmazonOpensearch/Requests/Es/DescribeDomainChangeProgressRequest.cs` |
| `DescribeDomainChangeProgressResponse` | `src/AmazonOpensearch/Models/DescribeDomainChangeProgressResponse.cs` |
| `DescribeDomainChangeProgressError` | `src/AmazonOpensearch/Errors/DescribeDomainChangeProgressError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeDomainChangeProgress1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainChangeProgress1(DescribeDomainChangeProgress1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `changeid` ← `Changeid`
- **Returns**: `DescribeDomainChangeProgressResponse`
- **Error**: `ApiException<DescribeDomainChangeProgress1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainChangeProgress1Request` | `src/AmazonOpensearch/Requests/Es/DescribeDomainChangeProgress1Request.cs` |
| `DescribeDomainChangeProgressResponse` | `src/AmazonOpensearch/Models/DescribeDomainChangeProgressResponse.cs` |
| `DescribeDomainChangeProgress1Error` | `src/AmazonOpensearch/Errors/DescribeDomainChangeProgress1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeElasticsearchDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeElasticsearchDomain(DescribeElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeElasticsearchDomainResponse`
- **Error**: `ApiException<DescribeElasticsearchDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeElasticsearchDomainRequest` | `src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainRequest.cs` |
| `DescribeElasticsearchDomainResponse` | `src/AmazonOpensearch/Models/DescribeElasticsearchDomainResponse.cs` |
| `DescribeElasticsearchDomainError` | `src/AmazonOpensearch/Errors/DescribeElasticsearchDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeElasticsearchDomainConfig2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeElasticsearchDomainConfig2(DescribeElasticsearchDomainConfig2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `DescribeElasticsearchDomainConfigResponse`
- **Error**: `ApiException<DescribeElasticsearchDomainConfig2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeElasticsearchDomainConfig2Request` | `src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainConfig2Request.cs` |
| `DescribeElasticsearchDomainConfigResponse` | `src/AmazonOpensearch/Models/DescribeElasticsearchDomainConfigResponse.cs` |
| `DescribeElasticsearchDomainConfig2Error` | `src/AmazonOpensearch/Errors/DescribeElasticsearchDomainConfig2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeElasticsearchDomains

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeElasticsearchDomains(DescribeElasticsearchDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeElasticsearchDomainsResponse`
- **Error**: `ApiException<DescribeElasticsearchDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeElasticsearchDomainsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainsRequest.cs` |
| `EsDomainInfo201511Request` | `src/AmazonOpensearch/Models/EsDomainInfo201511Request.cs` |
| `DescribeElasticsearchDomainsResponse` | `src/AmazonOpensearch/Models/DescribeElasticsearchDomainsResponse.cs` |
| `DescribeElasticsearchDomainsError` | `src/AmazonOpensearch/Errors/DescribeElasticsearchDomainsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeElasticsearchInstanceTypeLimits

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeElasticsearchInstanceTypeLimits(DescribeElasticsearchInstanceTypeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InstanceType`, `ElasticsearchVersion`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`
- **Returns**: `DescribeElasticsearchInstanceTypeLimitsResponse`
- **Error**: `ApiException<DescribeElasticsearchInstanceTypeLimitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeElasticsearchInstanceTypeLimitsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeElasticsearchInstanceTypeLimitsRequest.cs` |
| `InstanceTypeDescribeElasticsearchInstanceTypeLimits` | `src/AmazonOpensearch/Models/Enums/InstanceTypeDescribeElasticsearchInstanceTypeLimits.cs` |
| `DescribeElasticsearchInstanceTypeLimitsResponse` | `src/AmazonOpensearch/Models/DescribeElasticsearchInstanceTypeLimitsResponse.cs` |
| `DescribeElasticsearchInstanceTypeLimitsError` | `src/AmazonOpensearch/Errors/DescribeElasticsearchInstanceTypeLimitsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeInboundCrossClusterSearchConnections

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInboundCrossClusterSearchConnections(DescribeInboundCrossClusterSearchConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeInboundCrossClusterSearchConnectionsResponse`
- **Error**: `ApiException<DescribeInboundCrossClusterSearchConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPaginationTokenException([NotNullWhen(true)] out InvalidPaginationTokenException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInboundCrossClusterSearchConnectionsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeInboundCrossClusterSearchConnectionsRequest.cs` |
| `EsCcsInboundConnectionSearch201511Request` | `src/AmazonOpensearch/Models/EsCcsInboundConnectionSearch201511Request.cs` |
| `DescribeInboundCrossClusterSearchConnectionsResponse` | `src/AmazonOpensearch/Models/DescribeInboundCrossClusterSearchConnectionsResponse.cs` |
| `DescribeInboundCrossClusterSearchConnectionsError` | `src/AmazonOpensearch/Errors/DescribeInboundCrossClusterSearchConnectionsError.cs` |
| `InvalidPaginationTokenException` | `src/AmazonOpensearch/Models/InvalidPaginationTokenException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DescribeOutboundCrossClusterSearchConnections

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOutboundCrossClusterSearchConnections(DescribeOutboundCrossClusterSearchConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeOutboundCrossClusterSearchConnectionsResponse`
- **Error**: `ApiException<DescribeOutboundCrossClusterSearchConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPaginationTokenException([NotNullWhen(true)] out InvalidPaginationTokenException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOutboundCrossClusterSearchConnectionsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeOutboundCrossClusterSearchConnectionsRequest.cs` |
| `EsCcsOutboundConnectionSearch201511Request` | `src/AmazonOpensearch/Models/EsCcsOutboundConnectionSearch201511Request.cs` |
| `DescribeOutboundCrossClusterSearchConnectionsResponse` | `src/AmazonOpensearch/Models/DescribeOutboundCrossClusterSearchConnectionsResponse.cs` |
| `DescribeOutboundCrossClusterSearchConnectionsError` | `src/AmazonOpensearch/Errors/DescribeOutboundCrossClusterSearchConnectionsError.cs` |
| `InvalidPaginationTokenException` | `src/AmazonOpensearch/Models/InvalidPaginationTokenException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### DescribeReservedElasticsearchInstanceOfferings

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedElasticsearchInstanceOfferings(DescribeReservedElasticsearchInstanceOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `offeringId` ← `OfferingId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeReservedElasticsearchInstanceOfferingsResponse`
- **Error**: `ApiException<DescribeReservedElasticsearchInstanceOfferingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedElasticsearchInstanceOfferingsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeReservedElasticsearchInstanceOfferingsRequest.cs` |
| `DescribeReservedElasticsearchInstanceOfferingsResponse` | `src/AmazonOpensearch/Models/DescribeReservedElasticsearchInstanceOfferingsResponse.cs` |
| `DescribeReservedElasticsearchInstanceOfferingsError` | `src/AmazonOpensearch/Errors/DescribeReservedElasticsearchInstanceOfferingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeReservedElasticsearchInstances

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedElasticsearchInstances(DescribeReservedElasticsearchInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `reservationId` ← `ReservationId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `DescribeReservedElasticsearchInstancesResponse`
- **Error**: `ApiException<DescribeReservedElasticsearchInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedElasticsearchInstancesRequest` | `src/AmazonOpensearch/Requests/Es/DescribeReservedElasticsearchInstancesRequest.cs` |
| `DescribeReservedElasticsearchInstancesResponse` | `src/AmazonOpensearch/Models/DescribeReservedElasticsearchInstancesResponse.cs` |
| `DescribeReservedElasticsearchInstancesError` | `src/AmazonOpensearch/Errors/DescribeReservedElasticsearchInstancesError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### DescribeVpcEndpoints

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpoints(DescribeVpcEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeVpcEndpointsResponse`
- **Error**: `ApiException<DescribeVpcEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVpcEndpointsRequest` | `src/AmazonOpensearch/Requests/Es/DescribeVpcEndpointsRequest.cs` |
| `EsVpcEndpointsDescribe201511Request` | `src/AmazonOpensearch/Models/EsVpcEndpointsDescribe201511Request.cs` |
| `DescribeVpcEndpointsResponse` | `src/AmazonOpensearch/Models/DescribeVpcEndpointsResponse.cs` |
| `DescribeVpcEndpointsError` | `src/AmazonOpensearch/Errors/DescribeVpcEndpointsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetCompatibleElasticsearchVersions

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCompatibleElasticsearchVersions(GetCompatibleElasticsearchVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`
- **Returns**: `GetCompatibleElasticsearchVersionsResponse`
- **Error**: `ApiException<GetCompatibleElasticsearchVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCompatibleElasticsearchVersionsRequest` | `src/AmazonOpensearch/Requests/Es/GetCompatibleElasticsearchVersionsRequest.cs` |
| `GetCompatibleElasticsearchVersionsResponse` | `src/AmazonOpensearch/Models/GetCompatibleElasticsearchVersionsResponse.cs` |
| `GetCompatibleElasticsearchVersionsError` | `src/AmazonOpensearch/Errors/GetCompatibleElasticsearchVersionsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetUpgradeHistory

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUpgradeHistory(GetUpgradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `GetUpgradeHistoryResponse`
- **Error**: `ApiException<GetUpgradeHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUpgradeHistoryRequest` | `src/AmazonOpensearch/Requests/Es/GetUpgradeHistoryRequest.cs` |
| `GetUpgradeHistoryResponse` | `src/AmazonOpensearch/Models/GetUpgradeHistoryResponse.cs` |
| `GetUpgradeHistoryError` | `src/AmazonOpensearch/Errors/GetUpgradeHistoryError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetUpgradeHistory1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUpgradeHistory1(GetUpgradeHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `EsGetUpgradeHistoryResponse`
- **Error**: `ApiException<GetUpgradeHistory1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUpgradeHistory1Request` | `src/AmazonOpensearch/Requests/Es/GetUpgradeHistory1Request.cs` |
| `EsGetUpgradeHistoryResponse` | `src/AmazonOpensearch/Models/EsGetUpgradeHistoryResponse.cs` |
| `GetUpgradeHistory1Error` | `src/AmazonOpensearch/Errors/GetUpgradeHistory1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetUpgradeStatus

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUpgradeStatus(GetUpgradeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `GetUpgradeStatusResponse`
- **Error**: `ApiException<GetUpgradeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUpgradeStatusRequest` | `src/AmazonOpensearch/Requests/Es/GetUpgradeStatusRequest.cs` |
| `GetUpgradeStatusResponse` | `src/AmazonOpensearch/Models/GetUpgradeStatusResponse.cs` |
| `GetUpgradeStatusError` | `src/AmazonOpensearch/Errors/GetUpgradeStatusError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### GetUpgradeStatus1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUpgradeStatus1(GetUpgradeStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `EsGetUpgradeStatusResponse`
- **Error**: `ApiException<GetUpgradeStatus1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUpgradeStatus1Request` | `src/AmazonOpensearch/Requests/Es/GetUpgradeStatus1Request.cs` |
| `EsGetUpgradeStatusResponse` | `src/AmazonOpensearch/Models/EsGetUpgradeStatusResponse.cs` |
| `GetUpgradeStatus1Error` | `src/AmazonOpensearch/Errors/GetUpgradeStatus1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListElasticsearchInstanceTypes

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListElasticsearchInstanceTypes(ListElasticsearchInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ElasticsearchVersion`
- **Query params (wire ← C#)**: `domainName` ← `DomainName`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListElasticsearchInstanceTypesResponse`
- **Error**: `ApiException<ListElasticsearchInstanceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListElasticsearchInstanceTypesRequest` | `src/AmazonOpensearch/Requests/Es/ListElasticsearchInstanceTypesRequest.cs` |
| `ListElasticsearchInstanceTypesResponse` | `src/AmazonOpensearch/Models/ListElasticsearchInstanceTypesResponse.cs` |
| `ListElasticsearchInstanceTypesError` | `src/AmazonOpensearch/Errors/ListElasticsearchInstanceTypesError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListElasticsearchVersions

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListElasticsearchVersions(ListElasticsearchVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListElasticsearchVersionsResponse`
- **Error**: `ApiException<ListElasticsearchVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListElasticsearchVersionsRequest` | `src/AmazonOpensearch/Requests/Es/ListElasticsearchVersionsRequest.cs` |
| `ListElasticsearchVersionsResponse` | `src/AmazonOpensearch/Models/ListElasticsearchVersionsResponse.cs` |
| `ListElasticsearchVersionsError` | `src/AmazonOpensearch/Errors/ListElasticsearchVersionsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpointAccess

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpointAccess(ListVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `ListVpcEndpointAccessResponse`
- **Error**: `ApiException<ListVpcEndpointAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpointAccessRequest` | `src/AmazonOpensearch/Requests/Es/ListVpcEndpointAccessRequest.cs` |
| `ListVpcEndpointAccessResponse` | `src/AmazonOpensearch/Models/ListVpcEndpointAccessResponse.cs` |
| `ListVpcEndpointAccessError` | `src/AmazonOpensearch/Errors/ListVpcEndpointAccessError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpointAccess1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpointAccess1(ListVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `EsListVpcEndpointAccessResponse`
- **Error**: `ApiException<ListVpcEndpointAccess1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpointAccess1Request` | `src/AmazonOpensearch/Requests/Es/ListVpcEndpointAccess1Request.cs` |
| `EsListVpcEndpointAccessResponse` | `src/AmazonOpensearch/Models/EsListVpcEndpointAccessResponse.cs` |
| `ListVpcEndpointAccess1Error` | `src/AmazonOpensearch/Errors/ListVpcEndpointAccess1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpoints

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpoints(ListVpcEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `EsListVpcEndpointsResponse`
- **Error**: `ApiException<ListVpcEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpointsRequest` | `src/AmazonOpensearch/Requests/Es/ListVpcEndpointsRequest.cs` |
| `EsListVpcEndpointsResponse` | `src/AmazonOpensearch/Models/EsListVpcEndpointsResponse.cs` |
| `ListVpcEndpointsError` | `src/AmazonOpensearch/Errors/ListVpcEndpointsError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpointsForDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpointsForDomain(ListVpcEndpointsForDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `ListVpcEndpointsForDomainResponse`
- **Error**: `ApiException<ListVpcEndpointsForDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpointsForDomainRequest` | `src/AmazonOpensearch/Requests/Es/ListVpcEndpointsForDomainRequest.cs` |
| `ListVpcEndpointsForDomainResponse` | `src/AmazonOpensearch/Models/ListVpcEndpointsForDomainResponse.cs` |
| `ListVpcEndpointsForDomainError` | `src/AmazonOpensearch/Errors/ListVpcEndpointsForDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### ListVpcEndpointsForDomain1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVpcEndpointsForDomain1(ListVpcEndpointsForDomain1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`
- **Returns**: `EsListVpcEndpointsForDomainResponse`
- **Error**: `ApiException<ListVpcEndpointsForDomain1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVpcEndpointsForDomain1Request` | `src/AmazonOpensearch/Requests/Es/ListVpcEndpointsForDomain1Request.cs` |
| `EsListVpcEndpointsForDomainResponse` | `src/AmazonOpensearch/Models/EsListVpcEndpointsForDomainResponse.cs` |
| `ListVpcEndpointsForDomain1Error` | `src/AmazonOpensearch/Errors/ListVpcEndpointsForDomain1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### PurchaseReservedElasticsearchInstanceOffering

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PurchaseReservedElasticsearchInstanceOffering(PurchaseReservedElasticsearchInstanceOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PurchaseReservedElasticsearchInstanceOfferingResponse`
- **Error**: `ApiException<PurchaseReservedElasticsearchInstanceOfferingError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PurchaseReservedElasticsearchInstanceOfferingRequest` | `src/AmazonOpensearch/Requests/Es/PurchaseReservedElasticsearchInstanceOfferingRequest.cs` |
| `EsPurchaseReservedInstanceOffering201511Request` | `src/AmazonOpensearch/Models/EsPurchaseReservedInstanceOffering201511Request.cs` |
| `PurchaseReservedElasticsearchInstanceOfferingResponse` | `src/AmazonOpensearch/Models/PurchaseReservedElasticsearchInstanceOfferingResponse.cs` |
| `PurchaseReservedElasticsearchInstanceOfferingError` | `src/AmazonOpensearch/Errors/PurchaseReservedElasticsearchInstanceOfferingError.cs` |
| `ValidationExceptionModel` | `src/AmazonOpensearch/Models/ValidationExceptionModel.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RejectInboundCrossClusterSearchConnection

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RejectInboundCrossClusterSearchConnection(RejectInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CrossClusterSearchConnectionId`
- **Returns**: `RejectInboundCrossClusterSearchConnectionResponse`
- **Error**: `ApiException<RejectInboundCrossClusterSearchConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RejectInboundCrossClusterSearchConnectionRequest` | `src/AmazonOpensearch/Requests/Es/RejectInboundCrossClusterSearchConnectionRequest.cs` |
| `RejectInboundCrossClusterSearchConnectionResponse` | `src/AmazonOpensearch/Models/RejectInboundCrossClusterSearchConnectionResponse.cs` |
| `RejectInboundCrossClusterSearchConnectionError` | `src/AmazonOpensearch/Errors/RejectInboundCrossClusterSearchConnectionError.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |

### RevokeVpcEndpointAccess

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokeVpcEndpointAccess(RevokeVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RevokeVpcEndpointAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeVpcEndpointAccessRequest` | `src/AmazonOpensearch/Requests/Es/RevokeVpcEndpointAccessRequest.cs` |
| `OpensearchDomainRevokeVpcEndpointAccess202111Request` | `src/AmazonOpensearch/Models/OpensearchDomainRevokeVpcEndpointAccess202111Request.cs` |
| `RevokeVpcEndpointAccessError` | `src/AmazonOpensearch/Errors/RevokeVpcEndpointAccessError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### RevokeVpcEndpointAccess1

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokeVpcEndpointAccess1(RevokeVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RevokeVpcEndpointAccess1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeVpcEndpointAccess1Request` | `src/AmazonOpensearch/Requests/Es/RevokeVpcEndpointAccess1Request.cs` |
| `EsDomainRevokeVpcEndpointAccess201511Request` | `src/AmazonOpensearch/Models/EsDomainRevokeVpcEndpointAccess201511Request.cs` |
| `RevokeVpcEndpointAccess1Error` | `src/AmazonOpensearch/Errors/RevokeVpcEndpointAccess1Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### StartElasticsearchServiceSoftwareUpdate

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartElasticsearchServiceSoftwareUpdate(StartElasticsearchServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartElasticsearchServiceSoftwareUpdateResponse`
- **Error**: `ApiException<StartElasticsearchServiceSoftwareUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartElasticsearchServiceSoftwareUpdateRequest` | `src/AmazonOpensearch/Requests/Es/StartElasticsearchServiceSoftwareUpdateRequest.cs` |
| `EsServiceSoftwareUpdateStart201511Request` | `src/AmazonOpensearch/Models/EsServiceSoftwareUpdateStart201511Request.cs` |
| `StartElasticsearchServiceSoftwareUpdateResponse` | `src/AmazonOpensearch/Models/StartElasticsearchServiceSoftwareUpdateResponse.cs` |
| `StartElasticsearchServiceSoftwareUpdateError` | `src/AmazonOpensearch/Errors/StartElasticsearchServiceSoftwareUpdateError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ResourceNotFoundException` | `src/AmazonOpensearch/Models/ResourceNotFoundException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateElasticsearchDomainConfig2

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateElasticsearchDomainConfig2(UpdateElasticsearchDomainConfig2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DomainName`
- **Returns**: `UpdateElasticsearchDomainConfigResponse`
- **Error**: `ApiException<UpdateElasticsearchDomainConfig2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetInvalidTypeException([NotNullWhen(true)] out InvalidTypeException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateElasticsearchDomainConfig2Request` | `src/AmazonOpensearch/Requests/Es/UpdateElasticsearchDomainConfig2Request.cs` |
| `EsDomainConfig201511RequestAmazonOpenSearchServiceEsApi` | `src/AmazonOpensearch/Models/EsDomainConfig201511RequestAmazonOpenSearchServiceEsApi.cs` |
| `UpdateElasticsearchDomainConfigResponse` | `src/AmazonOpensearch/Models/UpdateElasticsearchDomainConfigResponse.cs` |
| `UpdateElasticsearchDomainConfig2Error` | `src/AmazonOpensearch/Errors/UpdateElasticsearchDomainConfig2Error.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `InvalidTypeException` | `src/AmazonOpensearch/Models/InvalidTypeException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpdateVpcEndpoint

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVpcEndpoint(UpdateVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateVpcEndpointResponse`
- **Error**: `ApiException<UpdateVpcEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVpcEndpointRequest` | `src/AmazonOpensearch/Requests/Es/UpdateVpcEndpointRequest.cs` |
| `EsVpcEndpointsUpdate201511Request` | `src/AmazonOpensearch/Models/EsVpcEndpointsUpdate201511Request.cs` |
| `UpdateVpcEndpointResponse` | `src/AmazonOpensearch/Models/UpdateVpcEndpointResponse.cs` |
| `UpdateVpcEndpointError` | `src/AmazonOpensearch/Errors/UpdateVpcEndpointError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `ConflictException` | `src/AmazonOpensearch/Models/ConflictException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

### UpgradeElasticsearchDomain

- **Server group**: `DefaultAmazonOpenSearchServiceCapabilityApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpgradeElasticsearchDomain(UpgradeElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpgradeElasticsearchDomainResponse`
- **Error**: `ApiException<UpgradeElasticsearchDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetBaseException([NotNullWhen(true)] out BaseException? value)` [400] · `TryGetDisabledOperationException([NotNullWhen(true)] out DisabledOperationException? value)` [409] · `TryGetInternalException([NotNullWhen(true)] out InternalException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpgradeElasticsearchDomainRequest` | `src/AmazonOpensearch/Requests/Es/UpgradeElasticsearchDomainRequest.cs` |
| `EsUpgradeDomain201511Request` | `src/AmazonOpensearch/Models/EsUpgradeDomain201511Request.cs` |
| `UpgradeElasticsearchDomainResponse` | `src/AmazonOpensearch/Models/UpgradeElasticsearchDomainResponse.cs` |
| `UpgradeElasticsearchDomainError` | `src/AmazonOpensearch/Errors/UpgradeElasticsearchDomainError.cs` |
| `BaseException` | `src/AmazonOpensearch/Models/BaseException.cs` |
| `DisabledOperationException` | `src/AmazonOpensearch/Models/DisabledOperationException.cs` |
| `InternalException` | `src/AmazonOpensearch/Models/InternalException.cs` |

