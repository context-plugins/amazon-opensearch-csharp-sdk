# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonOpensearchClient](src/AmazonOpensearch/AmazonOpensearchClient.cs)

## AccessPolicy

> Source: [AccessPolicy](src/AmazonOpensearch/Api/AccessPolicy.cs)

<details>
<summary><code>Task CreateAccessPolicy(CreateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data access policy for OpenSearch Serverless. Access policies limit access to collections and the resources within them, and allow a user to access that data irrespective of the access mechanism or network source. For more information, see Data access control for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicy.CreateAccessPolicy(new CreateAccessPolicyOperationRequest
    {
        XAmzTarget = XAmzTarget.OpenSearchServerlessCreateAccessPolicy,
    });
}
catch (ApiException<CreateAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessPolicyOperationRequest](src/AmazonOpensearch/Requests/AccessPolicy/CreateAccessPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateAccessPolicyError](src/AmazonOpensearch/Errors/CreateAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccessPolicy(DeleteAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch Serverless access policy. For more information, see Data access control for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicy.DeleteAccessPolicy(new DeleteAccessPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAccessPolicy.OpenSearchServerlessDeleteAccessPolicy,
    });
}
catch (ApiException<DeleteAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessPolicyOperationRequest](src/AmazonOpensearch/Requests/AccessPolicy/DeleteAccessPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessPolicyError](src/AmazonOpensearch/Errors/DeleteAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccessPolicy(GetAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an OpenSearch Serverless access policy. For more information, see Data access control for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicy.GetAccessPolicy(new GetAccessPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetAccessPolicy.OpenSearchServerlessGetAccessPolicy,
    });
}
catch (ApiException<GetAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccessPolicyOperationRequest](src/AmazonOpensearch/Requests/AccessPolicy/GetAccessPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetAccessPolicyError](src/AmazonOpensearch/Errors/GetAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccessPolicies(ListAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a list of OpenSearch Serverless access policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicy.ListAccessPolicies(new ListAccessPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetListAccessPolicies.OpenSearchServerlessListAccessPolicies,
    });
}
catch (ApiException<ListAccessPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessPoliciesOperationRequest](src/AmazonOpensearch/Requests/AccessPolicy/ListAccessPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListAccessPoliciesError](src/AmazonOpensearch/Errors/ListAccessPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccessPolicy(UpdateAccessPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an OpenSearch Serverless access policy. For more information, see Data access control for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccessPolicy.UpdateAccessPolicy(new UpdateAccessPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAccessPolicy.OpenSearchServerlessUpdateAccessPolicy,
    });
}
catch (ApiException<UpdateAccessPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccessPolicyOperationRequest](src/AmazonOpensearch/Requests/AccessPolicy/UpdateAccessPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateAccessPolicyError](src/AmazonOpensearch/Errors/UpdateAccessPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Capability

> Source: [Capability](src/AmazonOpensearch/Api/Capability.cs)

<details>
<summary><code>Task&lt;DeregisterCapabilityResponse&gt; DeregisterCapability(DeregisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters a capability from an OpenSearch UI application. This operation removes the capability and its associated configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capability.DeregisterCapability(new DeregisterCapabilityRequest
    {
        ApplicationId = "some example string",
        CapabilityName = "some example string",
    });
    // TODO: Handle 'response' of type DeregisterCapabilityResponse
}
catch (ApiException<DeregisterCapabilityError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterCapabilityRequest](src/AmazonOpensearch/Requests/Capability/DeregisterCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeregisterCapabilityResponse](src/AmazonOpensearch/Models/DeregisterCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeregisterCapabilityError](src/AmazonOpensearch/Errors/DeregisterCapabilityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCapabilityResponse&gt; GetCapability(GetCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a registered capability for an OpenSearch UI application, including its configuration and current status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capability.GetCapability(new GetCapabilityRequest
    {
        ApplicationId = "some example string",
        CapabilityName = "some example string",
    });
    // TODO: Handle 'response' of type GetCapabilityResponse
}
catch (ApiException<GetCapabilityError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCapabilityRequest](src/AmazonOpensearch/Requests/Capability/GetCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCapabilityResponse](src/AmazonOpensearch/Models/GetCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetCapabilityError](src/AmazonOpensearch/Errors/GetCapabilityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterCapabilityResponse&gt; RegisterCapability(RegisterCapabilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a capability for an OpenSearch UI application. Use this operation to enable specific capabilities, such as AI features, for a given application. The capability configuration defines the type and settings of the capability to register. For more information about the AI features, see Agentic AI for OpenSearch UI.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Capability.RegisterCapability(new RegisterCapabilityRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type RegisterCapabilityResponse
}
catch (ApiException<RegisterCapabilityError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterCapabilityRequest](src/AmazonOpensearch/Requests/Capability/RegisterCapabilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterCapabilityResponse](src/AmazonOpensearch/Models/RegisterCapabilityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RegisterCapabilityError](src/AmazonOpensearch/Errors/RegisterCapabilityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Collection

> Source: [Collection](src/AmazonOpensearch/Api/Collection.cs)

<details>
<summary><code>Task BatchGetCollection(BatchGetCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns attributes for one or more collections, including the collection endpoint, the OpenSearch Dashboards endpoint, and FIPS-compliant endpoints. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Collection.BatchGetCollection(new BatchGetCollectionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceCollectionApi.OpenSearchServerlessBatchGetCollection,
    });
}
catch (ApiException<BatchGetCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetCollectionOperationRequest](src/AmazonOpensearch/Requests/Collection/BatchGetCollectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[BatchGetCollectionError](src/AmazonOpensearch/Errors/BatchGetCollectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCollection(CreateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new OpenSearch Serverless collection. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Collection.CreateCollection(new CreateCollectionOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCollection.OpenSearchServerlessCreateCollection,
    });
}
catch (ApiException<CreateCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCollectionOperationRequest](src/AmazonOpensearch/Requests/Collection/CreateCollectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateCollectionError](src/AmazonOpensearch/Errors/CreateCollectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCollection(DeleteCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch Serverless collection. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Collection.DeleteCollection(new DeleteCollectionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCollection.OpenSearchServerlessDeleteCollection,
    });
}
catch (ApiException<DeleteCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCollectionOperationRequest](src/AmazonOpensearch/Requests/Collection/DeleteCollectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteCollectionError](src/AmazonOpensearch/Errors/DeleteCollectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCollections(ListCollectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all OpenSearch Serverless collections. For more information, see Creating and managing Amazon OpenSearch Serverless collections. Make sure to include an empty request body {} if you don't include any collection filters in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Collection.ListCollections(new ListCollectionsOperationRequest
    {
        XAmzTarget = XAmzTargetListCollections.OpenSearchServerlessListCollections,
    });
}
catch (ApiException<ListCollectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollectionsOperationRequest](src/AmazonOpensearch/Requests/Collection/ListCollectionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListCollectionsError](src/AmazonOpensearch/Errors/ListCollectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCollection(UpdateCollectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an OpenSearch Serverless collection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Collection.UpdateCollection(new UpdateCollectionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCollection.OpenSearchServerlessUpdateCollection,
    });
}
catch (ApiException<UpdateCollectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCollectionOperationRequest](src/AmazonOpensearch/Requests/Collection/UpdateCollectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateCollectionError](src/AmazonOpensearch/Errors/UpdateCollectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CollectionGroup

> Source: [CollectionGroup](src/AmazonOpensearch/Api/CollectionGroup.cs)

<details>
<summary><code>Task BatchGetCollectionGroup(BatchGetCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns attributes for one or more collection groups, including capacity limits and the number of collections in each group. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CollectionGroup.BatchGetCollectionGroup(new BatchGetCollectionGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceCollectionGroupApi.OpenSearchServerlessBatchGetCollectionGroup,
    });
}
catch (ApiException<BatchGetCollectionGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetCollectionGroupOperationRequest](src/AmazonOpensearch/Requests/CollectionGroup/BatchGetCollectionGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[BatchGetCollectionGroupError](src/AmazonOpensearch/Errors/BatchGetCollectionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCollectionGroup(CreateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a collection group within OpenSearch Serverless. Collection groups let you manage OpenSearch Compute Units (OCUs) at a group level, with multiple collections sharing the group's capacity limits. For more information, see Managing collection groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CollectionGroup.CreateCollectionGroup(new CreateCollectionGroupOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCollectionGroup.OpenSearchServerlessCreateCollectionGroup,
    });
}
catch (ApiException<CreateCollectionGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCollectionGroupOperationRequest](src/AmazonOpensearch/Requests/CollectionGroup/CreateCollectionGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateCollectionGroupError](src/AmazonOpensearch/Errors/CreateCollectionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCollectionGroup(DeleteCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a collection group. You can only delete empty collection groups that contain no collections. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CollectionGroup.DeleteCollectionGroup(new DeleteCollectionGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCollectionGroup.OpenSearchServerlessDeleteCollectionGroup,
    });
}
catch (ApiException<DeleteCollectionGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCollectionGroupOperationRequest](src/AmazonOpensearch/Requests/CollectionGroup/DeleteCollectionGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteCollectionGroupError](src/AmazonOpensearch/Errors/DeleteCollectionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCollectionGroups(ListCollectionGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of collection groups. For more information, see Creating and managing Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CollectionGroup.ListCollectionGroups(new ListCollectionGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListCollectionGroups.OpenSearchServerlessListCollectionGroups,
    });
}
catch (ApiException<ListCollectionGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCollectionGroupsOperationRequest](src/AmazonOpensearch/Requests/CollectionGroup/ListCollectionGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListCollectionGroupsError](src/AmazonOpensearch/Errors/ListCollectionGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCollectionGroup(UpdateCollectionGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the description and capacity limits of a collection group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CollectionGroup.UpdateCollectionGroup(new UpdateCollectionGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCollectionGroup.OpenSearchServerlessUpdateCollectionGroup,
    });
}
catch (ApiException<UpdateCollectionGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCollectionGroupOperationRequest](src/AmazonOpensearch/Requests/CollectionGroup/UpdateCollectionGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateCollectionGroupError](src/AmazonOpensearch/Errors/UpdateCollectionGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Config

> Source: [Config](src/AmazonOpensearch/Api/Config.cs)

<details>
<summary><code>Task&lt;CancelDomainConfigChangeResponse&gt; CancelDomainConfigChange(CancelDomainConfigChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pending configuration change on an Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.CancelDomainConfigChange(new CancelDomainConfigChangeRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type CancelDomainConfigChangeResponse
}
catch (ApiException<CancelDomainConfigChangeError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelDomainConfigChangeRequest](src/AmazonOpensearch/Requests/Config/CancelDomainConfigChangeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelDomainConfigChangeResponse](src/AmazonOpensearch/Models/CancelDomainConfigChangeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CancelDomainConfigChangeError](src/AmazonOpensearch/Errors/CancelDomainConfigChangeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelDomainConfigChangeResponse&gt; CancelDomainConfigChange1(CancelDomainConfigChange1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a pending configuration change on an Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.CancelDomainConfigChange1(new CancelDomainConfigChange1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type CancelDomainConfigChangeResponse
}
catch (ApiException<CancelDomainConfigChange1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelDomainConfigChange1Request](src/AmazonOpensearch/Requests/Config/CancelDomainConfigChange1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelDomainConfigChangeResponse](src/AmazonOpensearch/Models/CancelDomainConfigChangeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CancelDomainConfigChange1Error](src/AmazonOpensearch/Errors/CancelDomainConfigChange1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainConfigResponse&gt; DescribeDomainConfig(DescribeDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the configuration of an Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.DescribeDomainConfig(new DescribeDomainConfigRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainConfigResponse
}
catch (ApiException<DescribeDomainConfigError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainConfigRequest](src/AmazonOpensearch/Requests/Config/DescribeDomainConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainConfigResponse](src/AmazonOpensearch/Models/DescribeDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainConfigError](src/AmazonOpensearch/Errors/DescribeDomainConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeElasticsearchDomainConfigResponse&gt; DescribeElasticsearchDomainConfig(DescribeElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.DescribeElasticsearchDomainConfig(new DescribeElasticsearchDomainConfigRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeElasticsearchDomainConfigResponse
}
catch (ApiException<DescribeElasticsearchDomainConfigError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeElasticsearchDomainConfigRequest](src/AmazonOpensearch/Requests/Config/DescribeElasticsearchDomainConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeElasticsearchDomainConfigResponse](src/AmazonOpensearch/Models/DescribeElasticsearchDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeElasticsearchDomainConfigError](src/AmazonOpensearch/Errors/DescribeElasticsearchDomainConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDomainConfigResponse&gt; UpdateDomainConfig(UpdateDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the cluster configuration of the specified Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.UpdateDomainConfig(new UpdateDomainConfigRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDomainConfigResponse
}
catch (ApiException<UpdateDomainConfigError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainConfigRequest](src/AmazonOpensearch/Requests/Config/UpdateDomainConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDomainConfigResponse](src/AmazonOpensearch/Models/UpdateDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainConfigError](src/AmazonOpensearch/Errors/UpdateDomainConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateElasticsearchDomainConfigResponse&gt; UpdateElasticsearchDomainConfig(UpdateElasticsearchDomainConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Config.UpdateElasticsearchDomainConfig(new UpdateElasticsearchDomainConfigRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateElasticsearchDomainConfigResponse
}
catch (ApiException<UpdateElasticsearchDomainConfigError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateElasticsearchDomainConfigRequest](src/AmazonOpensearch/Requests/Config/UpdateElasticsearchDomainConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateElasticsearchDomainConfigResponse](src/AmazonOpensearch/Models/UpdateElasticsearchDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateElasticsearchDomainConfigError](src/AmazonOpensearch/Errors/UpdateElasticsearchDomainConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataSourceApi

> Source: [DataSourceApi](src/AmazonOpensearch/Api/DataSourceApi.cs)

<details>
<summary><code>Task&lt;AddDataSourceResponse&gt; AddDataSource(AddDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new direct-query data source to the specified domain. For more information, see Creating Amazon OpenSearch Service data source integrations with Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSourceApi.AddDataSource(new AddDataSourceRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type AddDataSourceResponse
}
catch (ApiException<AddDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddDataSourceRequest](src/AmazonOpensearch/Requests/DataSourceApi/AddDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddDataSourceResponse](src/AmazonOpensearch/Models/AddDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AddDataSourceError](src/AmazonOpensearch/Errors/AddDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDataSourceResponse&gt; DeleteDataSource(DeleteDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a direct-query data source. For more information, see Deleting an Amazon OpenSearch Service data source with Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSourceApi.DeleteDataSource(new DeleteDataSourceRequest
    {
        DomainName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDataSourceResponse
}
catch (ApiException<DeleteDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataSourceRequest](src/AmazonOpensearch/Requests/DataSourceApi/DeleteDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDataSourceResponse](src/AmazonOpensearch/Models/DeleteDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteDataSourceError](src/AmazonOpensearch/Errors/DeleteDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSourceResponse&gt; GetDataSource(GetDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a direct query data source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSourceApi.GetDataSource(new GetDataSourceRequest
    {
        DomainName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSourceResponse
}
catch (ApiException<GetDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSourceRequest](src/AmazonOpensearch/Requests/DataSourceApi/GetDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSourceResponse](src/AmazonOpensearch/Models/GetDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetDataSourceError](src/AmazonOpensearch/Errors/GetDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSourcesResponse&gt; ListDataSources(ListDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists direct-query data sources for a specific domain. For more information, see For more information, see Working with Amazon OpenSearch Service direct queries with Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSourceApi.ListDataSources(new ListDataSourcesRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourcesResponse
}
catch (ApiException<ListDataSourcesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourcesRequest](src/AmazonOpensearch/Requests/DataSourceApi/ListDataSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourcesResponse](src/AmazonOpensearch/Models/ListDataSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDataSourcesError](src/AmazonOpensearch/Errors/ListDataSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataSourceResponse&gt; UpdateDataSource(UpdateDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a direct-query data source. For more information, see Working with Amazon OpenSearch Service data source integrations with Amazon S3.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataSourceApi.UpdateDataSource(new UpdateDataSourceRequest
    {
        DomainName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDataSourceResponse
}
catch (ApiException<UpdateDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataSourceRequest](src/AmazonOpensearch/Requests/DataSourceApi/UpdateDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataSourceResponse](src/AmazonOpensearch/Models/UpdateDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateDataSourceError](src/AmazonOpensearch/Errors/UpdateDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Domain

> Source: [Domain](src/AmazonOpensearch/Api/Domain.cs)

<details>
<summary><code>Task&lt;ListDomainNamesResponse&gt; ListDomainNames(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the names of all Amazon OpenSearch Service domains owned by the current user in the active Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListDomainNames(new ListDomainNamesRequest());
    // TODO: Handle 'response' of type ListDomainNamesResponse
}
catch (ApiException<ListDomainNamesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainNamesRequest](src/AmazonOpensearch/Requests/Domain/ListDomainNamesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainNamesResponse](src/AmazonOpensearch/Models/ListDomainNamesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainNamesError](src/AmazonOpensearch/Errors/ListDomainNamesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListDomainNamesResponse&gt; ListDomainNames1(ListDomainNames1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the name of all Elasticsearch domains owned by the current user's account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListDomainNames1(new ListDomainNames1Request());
    // TODO: Handle 'response' of type EsListDomainNamesResponse
}
catch (ApiException<ListDomainNames1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainNames1Request](src/AmazonOpensearch/Requests/Domain/ListDomainNames1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListDomainNamesResponse](src/AmazonOpensearch/Models/EsListDomainNamesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainNames1Error](src/AmazonOpensearch/Errors/ListDomainNames1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainsForPackageResponse&gt; ListDomainsForPackage(ListDomainsForPackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListDomainsForPackage(new ListDomainsForPackageRequest
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainsForPackageResponse
}
catch (ApiException<ListDomainsForPackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainsForPackageRequest](src/AmazonOpensearch/Requests/Domain/ListDomainsForPackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainsForPackageResponse](src/AmazonOpensearch/Models/ListDomainsForPackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainsForPackageError](src/AmazonOpensearch/Errors/ListDomainsForPackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListDomainsForPackageResponse&gt; ListDomainsForPackage1(ListDomainsForPackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon ES domains associated with the package.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListDomainsForPackage1(new ListDomainsForPackage1Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type EsListDomainsForPackageResponse
}
catch (ApiException<ListDomainsForPackage1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainsForPackage1Request](src/AmazonOpensearch/Requests/Domain/ListDomainsForPackage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListDomainsForPackageResponse](src/AmazonOpensearch/Models/EsListDomainsForPackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainsForPackage1Error](src/AmazonOpensearch/Errors/ListDomainsForPackage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPackagesForDomainResponse&gt; ListPackagesForDomain(ListPackagesForDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListPackagesForDomain(new ListPackagesForDomainRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListPackagesForDomainResponse
}
catch (ApiException<ListPackagesForDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackagesForDomainRequest](src/AmazonOpensearch/Requests/Domain/ListPackagesForDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPackagesForDomainResponse](src/AmazonOpensearch/Models/ListPackagesForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPackagesForDomainError](src/AmazonOpensearch/Errors/ListPackagesForDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListPackagesForDomainResponse&gt; ListPackagesForDomain1(ListPackagesForDomain1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all packages associated with the Amazon ES domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Domain.ListPackagesForDomain1(new ListPackagesForDomain1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsListPackagesForDomainResponse
}
catch (ApiException<ListPackagesForDomain1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackagesForDomain1Request](src/AmazonOpensearch/Requests/Domain/ListPackagesForDomain1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListPackagesForDomainResponse](src/AmazonOpensearch/Models/EsListPackagesForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPackagesForDomain1Error](src/AmazonOpensearch/Errors/ListPackagesForDomain1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Es

> Source: [Es](src/AmazonOpensearch/Api/Es.cs)

<details>
<summary><code>Task&lt;AcceptInboundCrossClusterSearchConnectionResponse&gt; AcceptInboundCrossClusterSearchConnection(AcceptInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination domain owner to accept an inbound cross-cluster search connection request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.AcceptInboundCrossClusterSearchConnection(
        new AcceptInboundCrossClusterSearchConnectionRequest
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type AcceptInboundCrossClusterSearchConnectionResponse
}
catch (ApiException<AcceptInboundCrossClusterSearchConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInboundCrossClusterSearchConnectionRequest](src/AmazonOpensearch/Requests/Es/AcceptInboundCrossClusterSearchConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptInboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/AcceptInboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AcceptInboundCrossClusterSearchConnectionError](src/AmazonOpensearch/Errors/AcceptInboundCrossClusterSearchConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorizeVpcEndpointAccessResponse&gt; AuthorizeVpcEndpointAccess(AuthorizeVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.AuthorizeVpcEndpointAccess(new AuthorizeVpcEndpointAccessRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type AuthorizeVpcEndpointAccessResponse
}
catch (ApiException<AuthorizeVpcEndpointAccessError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthorizeVpcEndpointAccessRequest](src/AmazonOpensearch/Requests/Es/AuthorizeVpcEndpointAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorizeVpcEndpointAccessResponse](src/AmazonOpensearch/Models/AuthorizeVpcEndpointAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AuthorizeVpcEndpointAccessError](src/AmazonOpensearch/Errors/AuthorizeVpcEndpointAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AuthorizeVpcEndpointAccessResponse&gt; AuthorizeVpcEndpointAccess1(AuthorizeVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides access to an Amazon OpenSearch Service domain through the use of an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.AuthorizeVpcEndpointAccess1(new AuthorizeVpcEndpointAccess1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type AuthorizeVpcEndpointAccessResponse
}
catch (ApiException<AuthorizeVpcEndpointAccess1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthorizeVpcEndpointAccess1Request](src/AmazonOpensearch/Requests/Es/AuthorizeVpcEndpointAccess1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthorizeVpcEndpointAccessResponse](src/AmazonOpensearch/Models/AuthorizeVpcEndpointAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AuthorizeVpcEndpointAccess1Error](src/AmazonOpensearch/Errors/AuthorizeVpcEndpointAccess1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelElasticsearchServiceSoftwareUpdateResponse&gt; CancelElasticsearchServiceSoftwareUpdate(CancelElasticsearchServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a scheduled service software update for an Amazon ES domain. You can only perform this operation before the AutomatedUpdateDate and when the UpdateStatus is in the PENDING_UPDATE state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.CancelElasticsearchServiceSoftwareUpdate(
        new CancelElasticsearchServiceSoftwareUpdateRequest());
    // TODO: Handle 'response' of type CancelElasticsearchServiceSoftwareUpdateResponse
}
catch (ApiException<CancelElasticsearchServiceSoftwareUpdateError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelElasticsearchServiceSoftwareUpdateRequest](src/AmazonOpensearch/Requests/Es/CancelElasticsearchServiceSoftwareUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelElasticsearchServiceSoftwareUpdateResponse](src/AmazonOpensearch/Models/CancelElasticsearchServiceSoftwareUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CancelElasticsearchServiceSoftwareUpdateError](src/AmazonOpensearch/Errors/CancelElasticsearchServiceSoftwareUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateElasticsearchDomainResponse&gt; CreateElasticsearchDomain(CreateElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Elasticsearch domain. For more information, see Creating Elasticsearch Domains in the Amazon Elasticsearch Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.CreateElasticsearchDomain(new CreateElasticsearchDomainRequest());
    // TODO: Handle 'response' of type CreateElasticsearchDomainResponse
}
catch (ApiException<CreateElasticsearchDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateElasticsearchDomainRequest](src/AmazonOpensearch/Requests/Es/CreateElasticsearchDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateElasticsearchDomainResponse](src/AmazonOpensearch/Models/CreateElasticsearchDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateElasticsearchDomainError](src/AmazonOpensearch/Errors/CreateElasticsearchDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateOutboundCrossClusterSearchConnectionResponse&gt; CreateOutboundCrossClusterSearchConnection(CreateOutboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cross-cluster search connection from a source domain to a destination domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.CreateOutboundCrossClusterSearchConnection(
        new CreateOutboundCrossClusterSearchConnectionRequest());
    // TODO: Handle 'response' of type CreateOutboundCrossClusterSearchConnectionResponse
}
catch (ApiException<CreateOutboundCrossClusterSearchConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOutboundCrossClusterSearchConnectionRequest](src/AmazonOpensearch/Requests/Es/CreateOutboundCrossClusterSearchConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOutboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/CreateOutboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateOutboundCrossClusterSearchConnectionError](src/AmazonOpensearch/Errors/CreateOutboundCrossClusterSearchConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateVpcEndpointResponse&gt; CreateVpcEndpoint(CreateVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon OpenSearch Service-managed VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.CreateVpcEndpoint(new CreateVpcEndpointRequest());
    // TODO: Handle 'response' of type CreateVpcEndpointResponse
}
catch (ApiException<CreateVpcEndpointError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcEndpointRequest](src/AmazonOpensearch/Requests/Es/CreateVpcEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVpcEndpointResponse](src/AmazonOpensearch/Models/CreateVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateVpcEndpointError](src/AmazonOpensearch/Errors/CreateVpcEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteElasticsearchDomainResponse&gt; DeleteElasticsearchDomain(DeleteElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes the specified Elasticsearch domain and all of its data. Once a domain is deleted, it cannot be recovered.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DeleteElasticsearchDomain(new DeleteElasticsearchDomainRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteElasticsearchDomainResponse
}
catch (ApiException<DeleteElasticsearchDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteElasticsearchDomainRequest](src/AmazonOpensearch/Requests/Es/DeleteElasticsearchDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteElasticsearchDomainResponse](src/AmazonOpensearch/Models/DeleteElasticsearchDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteElasticsearchDomainError](src/AmazonOpensearch/Errors/DeleteElasticsearchDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteElasticsearchServiceRole(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the service-linked role that Elasticsearch Service uses to manage and maintain VPC domains. Role deletion will fail if any existing VPC domains use the role. You must delete any such Elasticsearch domains before deleting the role. See Deleting Elasticsearch Service Role in VPC Endpoints for Amazon Elasticsearch Service Domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DeleteElasticsearchServiceRole();
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteElasticsearchServiceRoleError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteElasticsearchServiceRoleError](src/AmazonOpensearch/Errors/DeleteElasticsearchServiceRoleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteInboundCrossClusterSearchConnectionResponse&gt; DeleteInboundCrossClusterSearchConnection(DeleteInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination domain owner to delete an existing inbound cross-cluster search connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DeleteInboundCrossClusterSearchConnection(
        new DeleteInboundCrossClusterSearchConnectionRequest
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type DeleteInboundCrossClusterSearchConnectionResponse
}
catch (ApiException<DeleteInboundCrossClusterSearchConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInboundCrossClusterSearchConnectionRequest](src/AmazonOpensearch/Requests/Es/DeleteInboundCrossClusterSearchConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteInboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/DeleteInboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteInboundCrossClusterSearchConnectionError](src/AmazonOpensearch/Errors/DeleteInboundCrossClusterSearchConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteOutboundCrossClusterSearchConnectionResponse&gt; DeleteOutboundCrossClusterSearchConnection(DeleteOutboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the source domain owner to delete an existing outbound cross-cluster search connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DeleteOutboundCrossClusterSearchConnection(
        new DeleteOutboundCrossClusterSearchConnectionRequest
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type DeleteOutboundCrossClusterSearchConnectionResponse
}
catch (ApiException<DeleteOutboundCrossClusterSearchConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOutboundCrossClusterSearchConnectionRequest](src/AmazonOpensearch/Requests/Es/DeleteOutboundCrossClusterSearchConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteOutboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/DeleteOutboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteOutboundCrossClusterSearchConnectionError](src/AmazonOpensearch/Errors/DeleteOutboundCrossClusterSearchConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVpcEndpointResponse&gt; DeleteVpcEndpoint(DeleteVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DeleteVpcEndpoint(new DeleteVpcEndpointRequest
    {
        VpcEndpointId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVpcEndpointResponse
}
catch (ApiException<DeleteVpcEndpointError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcEndpointRequest](src/AmazonOpensearch/Requests/Es/DeleteVpcEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVpcEndpointResponse](src/AmazonOpensearch/Models/DeleteVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcEndpointError](src/AmazonOpensearch/Errors/DeleteVpcEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainAutoTunesResponse&gt; DescribeDomainAutoTunes(DescribeDomainAutoTunesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of optimizations that Auto-Tune has made to an Amazon OpenSearch Service domain. For more information, see Auto-Tune for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeDomainAutoTunes(new DescribeDomainAutoTunesRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainAutoTunesResponse
}
catch (ApiException<DescribeDomainAutoTunesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainAutoTunesRequest](src/AmazonOpensearch/Requests/Es/DescribeDomainAutoTunesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainAutoTunesResponse](src/AmazonOpensearch/Models/DescribeDomainAutoTunesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainAutoTunesError](src/AmazonOpensearch/Errors/DescribeDomainAutoTunesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsDescribeDomainAutoTunesResponse&gt; DescribeDomainAutoTunes1(DescribeDomainAutoTunes1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides scheduled Auto-Tune action details for the Elasticsearch domain, such as Auto-Tune action type, description, severity, and scheduled date.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeDomainAutoTunes1(new DescribeDomainAutoTunes1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsDescribeDomainAutoTunesResponse
}
catch (ApiException<DescribeDomainAutoTunes1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainAutoTunes1Request](src/AmazonOpensearch/Requests/Es/DescribeDomainAutoTunes1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsDescribeDomainAutoTunesResponse](src/AmazonOpensearch/Models/EsDescribeDomainAutoTunesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainAutoTunes1Error](src/AmazonOpensearch/Errors/DescribeDomainAutoTunes1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainChangeProgressResponse&gt; DescribeDomainChangeProgress(DescribeDomainChangeProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the current blue/green deployment happening on an Amazon OpenSearch Service domain. For more information, see Making configuration changes in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeDomainChangeProgress(new DescribeDomainChangeProgressRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainChangeProgressResponse
}
catch (ApiException<DescribeDomainChangeProgressError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainChangeProgressRequest](src/AmazonOpensearch/Requests/Es/DescribeDomainChangeProgressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainChangeProgressResponse](src/AmazonOpensearch/Models/DescribeDomainChangeProgressResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainChangeProgressError](src/AmazonOpensearch/Errors/DescribeDomainChangeProgressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainChangeProgressResponse&gt; DescribeDomainChangeProgress1(DescribeDomainChangeProgress1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the current blue/green deployment happening on a domain, including a change ID, status, and progress stages.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeDomainChangeProgress1(new DescribeDomainChangeProgress1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainChangeProgressResponse
}
catch (ApiException<DescribeDomainChangeProgress1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainChangeProgress1Request](src/AmazonOpensearch/Requests/Es/DescribeDomainChangeProgress1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainChangeProgressResponse](src/AmazonOpensearch/Models/DescribeDomainChangeProgressResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainChangeProgress1Error](src/AmazonOpensearch/Errors/DescribeDomainChangeProgress1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeElasticsearchDomainResponse&gt; DescribeElasticsearchDomain(DescribeElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns domain configuration information about the specified Elasticsearch domain, including the domain ID, domain endpoint, and domain ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeElasticsearchDomain(new DescribeElasticsearchDomainRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeElasticsearchDomainResponse
}
catch (ApiException<DescribeElasticsearchDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeElasticsearchDomainRequest](src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeElasticsearchDomainResponse](src/AmazonOpensearch/Models/DescribeElasticsearchDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeElasticsearchDomainError](src/AmazonOpensearch/Errors/DescribeElasticsearchDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeElasticsearchDomainConfigResponse&gt; DescribeElasticsearchDomainConfig2(DescribeElasticsearchDomainConfig2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides cluster configuration information about the specified Elasticsearch domain, such as the state, creation date, update version, and update date for cluster options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeElasticsearchDomainConfig2(new DescribeElasticsearchDomainConfig2Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeElasticsearchDomainConfigResponse
}
catch (ApiException<DescribeElasticsearchDomainConfig2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeElasticsearchDomainConfig2Request](src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainConfig2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeElasticsearchDomainConfigResponse](src/AmazonOpensearch/Models/DescribeElasticsearchDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeElasticsearchDomainConfig2Error](src/AmazonOpensearch/Errors/DescribeElasticsearchDomainConfig2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeElasticsearchDomainsResponse&gt; DescribeElasticsearchDomains(DescribeElasticsearchDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns domain configuration information about the specified Elasticsearch domains, including the domain ID, domain endpoint, and domain ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeElasticsearchDomains(new DescribeElasticsearchDomainsRequest());
    // TODO: Handle 'response' of type DescribeElasticsearchDomainsResponse
}
catch (ApiException<DescribeElasticsearchDomainsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeElasticsearchDomainsRequest](src/AmazonOpensearch/Requests/Es/DescribeElasticsearchDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeElasticsearchDomainsResponse](src/AmazonOpensearch/Models/DescribeElasticsearchDomainsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeElasticsearchDomainsError](src/AmazonOpensearch/Errors/DescribeElasticsearchDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeElasticsearchInstanceTypeLimitsResponse&gt; DescribeElasticsearchInstanceTypeLimits(DescribeElasticsearchInstanceTypeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe Elasticsearch Limits for a given InstanceType and ElasticsearchVersion. When modifying existing Domain, specify the DomainName to know what Limits are supported for modifying.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeElasticsearchInstanceTypeLimits(
        new DescribeElasticsearchInstanceTypeLimitsRequest
        {
            InstanceType = InstanceTypeDescribeElasticsearchInstanceTypeLimits.M3MediumElasticsearch,
            ElasticsearchVersion = "some example string",
        });
    // TODO: Handle 'response' of type DescribeElasticsearchInstanceTypeLimitsResponse
}
catch (ApiException<DescribeElasticsearchInstanceTypeLimitsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeElasticsearchInstanceTypeLimitsRequest](src/AmazonOpensearch/Requests/Es/DescribeElasticsearchInstanceTypeLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeElasticsearchInstanceTypeLimitsResponse](src/AmazonOpensearch/Models/DescribeElasticsearchInstanceTypeLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeElasticsearchInstanceTypeLimitsError](src/AmazonOpensearch/Errors/DescribeElasticsearchInstanceTypeLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInboundCrossClusterSearchConnectionsResponse&gt; DescribeInboundCrossClusterSearchConnections(DescribeInboundCrossClusterSearchConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the inbound cross-cluster search connections for a destination domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeInboundCrossClusterSearchConnections(
        new DescribeInboundCrossClusterSearchConnectionsRequest());
    // TODO: Handle 'response' of type DescribeInboundCrossClusterSearchConnectionsResponse
}
catch (ApiException<DescribeInboundCrossClusterSearchConnectionsError> ex)
{
    if (ex.Error.TryGetInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInboundCrossClusterSearchConnectionsRequest](src/AmazonOpensearch/Requests/Es/DescribeInboundCrossClusterSearchConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInboundCrossClusterSearchConnectionsResponse](src/AmazonOpensearch/Models/DescribeInboundCrossClusterSearchConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeInboundCrossClusterSearchConnectionsError](src/AmazonOpensearch/Errors/DescribeInboundCrossClusterSearchConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeOutboundCrossClusterSearchConnectionsResponse&gt; DescribeOutboundCrossClusterSearchConnections(DescribeOutboundCrossClusterSearchConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the outbound cross-cluster search connections for a source domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeOutboundCrossClusterSearchConnections(
        new DescribeOutboundCrossClusterSearchConnectionsRequest());
    // TODO: Handle 'response' of type DescribeOutboundCrossClusterSearchConnectionsResponse
}
catch (ApiException<DescribeOutboundCrossClusterSearchConnectionsError> ex)
{
    if (ex.Error.TryGetInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOutboundCrossClusterSearchConnectionsRequest](src/AmazonOpensearch/Requests/Es/DescribeOutboundCrossClusterSearchConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOutboundCrossClusterSearchConnectionsResponse](src/AmazonOpensearch/Models/DescribeOutboundCrossClusterSearchConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeOutboundCrossClusterSearchConnectionsError](src/AmazonOpensearch/Errors/DescribeOutboundCrossClusterSearchConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReservedElasticsearchInstanceOfferingsResponse&gt; DescribeReservedElasticsearchInstanceOfferings(DescribeReservedElasticsearchInstanceOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists available reserved Elasticsearch instance offerings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeReservedElasticsearchInstanceOfferings(
        new DescribeReservedElasticsearchInstanceOfferingsRequest());
    // TODO: Handle 'response' of type DescribeReservedElasticsearchInstanceOfferingsResponse
}
catch (ApiException<DescribeReservedElasticsearchInstanceOfferingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedElasticsearchInstanceOfferingsRequest](src/AmazonOpensearch/Requests/Es/DescribeReservedElasticsearchInstanceOfferingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReservedElasticsearchInstanceOfferingsResponse](src/AmazonOpensearch/Models/DescribeReservedElasticsearchInstanceOfferingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedElasticsearchInstanceOfferingsError](src/AmazonOpensearch/Errors/DescribeReservedElasticsearchInstanceOfferingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReservedElasticsearchInstancesResponse&gt; DescribeReservedElasticsearchInstances(DescribeReservedElasticsearchInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about reserved Elasticsearch instances for this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeReservedElasticsearchInstances(
        new DescribeReservedElasticsearchInstancesRequest());
    // TODO: Handle 'response' of type DescribeReservedElasticsearchInstancesResponse
}
catch (ApiException<DescribeReservedElasticsearchInstancesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedElasticsearchInstancesRequest](src/AmazonOpensearch/Requests/Es/DescribeReservedElasticsearchInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReservedElasticsearchInstancesResponse](src/AmazonOpensearch/Models/DescribeReservedElasticsearchInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedElasticsearchInstancesError](src/AmazonOpensearch/Errors/DescribeReservedElasticsearchInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeVpcEndpointsResponse&gt; DescribeVpcEndpoints(DescribeVpcEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more Amazon OpenSearch Service-managed VPC endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.DescribeVpcEndpoints(new DescribeVpcEndpointsRequest());
    // TODO: Handle 'response' of type DescribeVpcEndpointsResponse
}
catch (ApiException<DescribeVpcEndpointsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVpcEndpointsRequest](src/AmazonOpensearch/Requests/Es/DescribeVpcEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeVpcEndpointsResponse](src/AmazonOpensearch/Models/DescribeVpcEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeVpcEndpointsError](src/AmazonOpensearch/Errors/DescribeVpcEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCompatibleElasticsearchVersionsResponse&gt; GetCompatibleElasticsearchVersions(GetCompatibleElasticsearchVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of upgrade compatible Elastisearch versions. You can optionally pass a DomainName to get all upgrade compatible Elasticsearch versions for that specific domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.GetCompatibleElasticsearchVersions(new GetCompatibleElasticsearchVersionsRequest());
    // TODO: Handle 'response' of type GetCompatibleElasticsearchVersionsResponse
}
catch (ApiException<GetCompatibleElasticsearchVersionsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCompatibleElasticsearchVersionsRequest](src/AmazonOpensearch/Requests/Es/GetCompatibleElasticsearchVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCompatibleElasticsearchVersionsResponse](src/AmazonOpensearch/Models/GetCompatibleElasticsearchVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetCompatibleElasticsearchVersionsError](src/AmazonOpensearch/Errors/GetCompatibleElasticsearchVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUpgradeHistoryResponse&gt; GetUpgradeHistory(GetUpgradeHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the complete history of the last 10 upgrades performed on an Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.GetUpgradeHistory(new GetUpgradeHistoryRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type GetUpgradeHistoryResponse
}
catch (ApiException<GetUpgradeHistoryError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUpgradeHistoryRequest](src/AmazonOpensearch/Requests/Es/GetUpgradeHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUpgradeHistoryResponse](src/AmazonOpensearch/Models/GetUpgradeHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetUpgradeHistoryError](src/AmazonOpensearch/Errors/GetUpgradeHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsGetUpgradeHistoryResponse&gt; GetUpgradeHistory1(GetUpgradeHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the complete history of the last 10 upgrades that were performed on the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.GetUpgradeHistory1(new GetUpgradeHistory1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsGetUpgradeHistoryResponse
}
catch (ApiException<GetUpgradeHistory1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUpgradeHistory1Request](src/AmazonOpensearch/Requests/Es/GetUpgradeHistory1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsGetUpgradeHistoryResponse](src/AmazonOpensearch/Models/EsGetUpgradeHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetUpgradeHistory1Error](src/AmazonOpensearch/Errors/GetUpgradeHistory1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetUpgradeStatusResponse&gt; GetUpgradeStatus(GetUpgradeStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the most recent status of the last upgrade or upgrade eligibility check performed on an Amazon OpenSearch Service domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.GetUpgradeStatus(new GetUpgradeStatusRequest { DomainName = "some example string" });
    // TODO: Handle 'response' of type GetUpgradeStatusResponse
}
catch (ApiException<GetUpgradeStatusError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUpgradeStatusRequest](src/AmazonOpensearch/Requests/Es/GetUpgradeStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUpgradeStatusResponse](src/AmazonOpensearch/Models/GetUpgradeStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetUpgradeStatusError](src/AmazonOpensearch/Errors/GetUpgradeStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsGetUpgradeStatusResponse&gt; GetUpgradeStatus1(GetUpgradeStatus1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the latest status of the last upgrade or upgrade eligibility check that was performed on the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.GetUpgradeStatus1(new GetUpgradeStatus1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsGetUpgradeStatusResponse
}
catch (ApiException<GetUpgradeStatus1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUpgradeStatus1Request](src/AmazonOpensearch/Requests/Es/GetUpgradeStatus1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsGetUpgradeStatusResponse](src/AmazonOpensearch/Models/EsGetUpgradeStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetUpgradeStatus1Error](src/AmazonOpensearch/Errors/GetUpgradeStatus1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListElasticsearchInstanceTypesResponse&gt; ListElasticsearchInstanceTypes(ListElasticsearchInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all Elasticsearch instance types that are supported for given ElasticsearchVersion

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListElasticsearchInstanceTypes(new ListElasticsearchInstanceTypesRequest
    {
        ElasticsearchVersion = "some example string",
    });
    // TODO: Handle 'response' of type ListElasticsearchInstanceTypesResponse
}
catch (ApiException<ListElasticsearchInstanceTypesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListElasticsearchInstanceTypesRequest](src/AmazonOpensearch/Requests/Es/ListElasticsearchInstanceTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListElasticsearchInstanceTypesResponse](src/AmazonOpensearch/Models/ListElasticsearchInstanceTypesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListElasticsearchInstanceTypesError](src/AmazonOpensearch/Errors/ListElasticsearchInstanceTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListElasticsearchVersionsResponse&gt; ListElasticsearchVersions(ListElasticsearchVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all supported Elasticsearch versions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListElasticsearchVersions(new ListElasticsearchVersionsRequest());
    // TODO: Handle 'response' of type ListElasticsearchVersionsResponse
}
catch (ApiException<ListElasticsearchVersionsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListElasticsearchVersionsRequest](src/AmazonOpensearch/Requests/Es/ListElasticsearchVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListElasticsearchVersionsResponse](src/AmazonOpensearch/Models/ListElasticsearchVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListElasticsearchVersionsError](src/AmazonOpensearch/Errors/ListElasticsearchVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcEndpointAccessResponse&gt; ListVpcEndpointAccess(ListVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about each Amazon Web Services principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListVpcEndpointAccess(new ListVpcEndpointAccessRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListVpcEndpointAccessResponse
}
catch (ApiException<ListVpcEndpointAccessError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpointAccessRequest](src/AmazonOpensearch/Requests/Es/ListVpcEndpointAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcEndpointAccessResponse](src/AmazonOpensearch/Models/ListVpcEndpointAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpointAccessError](src/AmazonOpensearch/Errors/ListVpcEndpointAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListVpcEndpointAccessResponse&gt; ListVpcEndpointAccess1(ListVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about each principal that is allowed to access a given Amazon OpenSearch Service domain through the use of an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListVpcEndpointAccess1(new ListVpcEndpointAccess1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsListVpcEndpointAccessResponse
}
catch (ApiException<ListVpcEndpointAccess1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpointAccess1Request](src/AmazonOpensearch/Requests/Es/ListVpcEndpointAccess1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListVpcEndpointAccessResponse](src/AmazonOpensearch/Models/EsListVpcEndpointAccessResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpointAccess1Error](src/AmazonOpensearch/Errors/ListVpcEndpointAccess1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListVpcEndpointsResponse&gt; ListVpcEndpoints(ListVpcEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListVpcEndpoints(new ListVpcEndpointsRequest());
    // TODO: Handle 'response' of type EsListVpcEndpointsResponse
}
catch (ApiException<ListVpcEndpointsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpointsRequest](src/AmazonOpensearch/Requests/Es/ListVpcEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListVpcEndpointsResponse](src/AmazonOpensearch/Models/EsListVpcEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpointsError](src/AmazonOpensearch/Errors/ListVpcEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcEndpointsForDomainResponse&gt; ListVpcEndpointsForDomain(ListVpcEndpointsForDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListVpcEndpointsForDomain(new ListVpcEndpointsForDomainRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListVpcEndpointsForDomainResponse
}
catch (ApiException<ListVpcEndpointsForDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpointsForDomainRequest](src/AmazonOpensearch/Requests/Es/ListVpcEndpointsForDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcEndpointsForDomainResponse](src/AmazonOpensearch/Models/ListVpcEndpointsForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpointsForDomainError](src/AmazonOpensearch/Errors/ListVpcEndpointsForDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListVpcEndpointsForDomainResponse&gt; ListVpcEndpointsForDomain1(ListVpcEndpointsForDomain1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all Amazon OpenSearch Service-managed VPC endpoints associated with a particular domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.ListVpcEndpointsForDomain1(new ListVpcEndpointsForDomain1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsListVpcEndpointsForDomainResponse
}
catch (ApiException<ListVpcEndpointsForDomain1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpointsForDomain1Request](src/AmazonOpensearch/Requests/Es/ListVpcEndpointsForDomain1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListVpcEndpointsForDomainResponse](src/AmazonOpensearch/Models/EsListVpcEndpointsForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpointsForDomain1Error](src/AmazonOpensearch/Errors/ListVpcEndpointsForDomain1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseReservedElasticsearchInstanceOfferingResponse&gt; PurchaseReservedElasticsearchInstanceOffering(PurchaseReservedElasticsearchInstanceOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to purchase reserved Elasticsearch instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.PurchaseReservedElasticsearchInstanceOffering(
        new PurchaseReservedElasticsearchInstanceOfferingRequest());
    // TODO: Handle 'response' of type PurchaseReservedElasticsearchInstanceOfferingResponse
}
catch (ApiException<PurchaseReservedElasticsearchInstanceOfferingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseReservedElasticsearchInstanceOfferingRequest](src/AmazonOpensearch/Requests/Es/PurchaseReservedElasticsearchInstanceOfferingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseReservedElasticsearchInstanceOfferingResponse](src/AmazonOpensearch/Models/PurchaseReservedElasticsearchInstanceOfferingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[PurchaseReservedElasticsearchInstanceOfferingError](src/AmazonOpensearch/Errors/PurchaseReservedElasticsearchInstanceOfferingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectInboundCrossClusterSearchConnectionResponse&gt; RejectInboundCrossClusterSearchConnection(RejectInboundCrossClusterSearchConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination domain owner to reject an inbound cross-cluster search connection request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.RejectInboundCrossClusterSearchConnection(
        new RejectInboundCrossClusterSearchConnectionRequest
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type RejectInboundCrossClusterSearchConnectionResponse
}
catch (ApiException<RejectInboundCrossClusterSearchConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectInboundCrossClusterSearchConnectionRequest](src/AmazonOpensearch/Requests/Es/RejectInboundCrossClusterSearchConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectInboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/RejectInboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RejectInboundCrossClusterSearchConnectionError](src/AmazonOpensearch/Errors/RejectInboundCrossClusterSearchConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RevokeVpcEndpointAccess(RevokeVpcEndpointAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.RevokeVpcEndpointAccess(new RevokeVpcEndpointAccessRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RevokeVpcEndpointAccessError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeVpcEndpointAccessRequest](src/AmazonOpensearch/Requests/Es/RevokeVpcEndpointAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RevokeVpcEndpointAccessError](src/AmazonOpensearch/Errors/RevokeVpcEndpointAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RevokeVpcEndpointAccess1(RevokeVpcEndpointAccess1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes access to an Amazon OpenSearch Service domain that was provided through an interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.RevokeVpcEndpointAccess1(new RevokeVpcEndpointAccess1Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RevokeVpcEndpointAccess1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeVpcEndpointAccess1Request](src/AmazonOpensearch/Requests/Es/RevokeVpcEndpointAccess1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RevokeVpcEndpointAccess1Error](src/AmazonOpensearch/Errors/RevokeVpcEndpointAccess1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartElasticsearchServiceSoftwareUpdateResponse&gt; StartElasticsearchServiceSoftwareUpdate(StartElasticsearchServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Schedules a service software update for an Amazon ES domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.StartElasticsearchServiceSoftwareUpdate(
        new StartElasticsearchServiceSoftwareUpdateRequest());
    // TODO: Handle 'response' of type StartElasticsearchServiceSoftwareUpdateResponse
}
catch (ApiException<StartElasticsearchServiceSoftwareUpdateError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartElasticsearchServiceSoftwareUpdateRequest](src/AmazonOpensearch/Requests/Es/StartElasticsearchServiceSoftwareUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartElasticsearchServiceSoftwareUpdateResponse](src/AmazonOpensearch/Models/StartElasticsearchServiceSoftwareUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StartElasticsearchServiceSoftwareUpdateError](src/AmazonOpensearch/Errors/StartElasticsearchServiceSoftwareUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateElasticsearchDomainConfigResponse&gt; UpdateElasticsearchDomainConfig2(UpdateElasticsearchDomainConfig2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the cluster configuration of the specified Elasticsearch domain, setting as setting the instance type and the number of instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.UpdateElasticsearchDomainConfig2(new UpdateElasticsearchDomainConfig2Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateElasticsearchDomainConfigResponse
}
catch (ApiException<UpdateElasticsearchDomainConfig2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateElasticsearchDomainConfig2Request](src/AmazonOpensearch/Requests/Es/UpdateElasticsearchDomainConfig2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateElasticsearchDomainConfigResponse](src/AmazonOpensearch/Models/UpdateElasticsearchDomainConfigResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateElasticsearchDomainConfig2Error](src/AmazonOpensearch/Errors/UpdateElasticsearchDomainConfig2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVpcEndpointResponse&gt; UpdateVpcEndpoint(UpdateVpcEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.UpdateVpcEndpoint(new UpdateVpcEndpointRequest());
    // TODO: Handle 'response' of type UpdateVpcEndpointResponse
}
catch (ApiException<UpdateVpcEndpointError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVpcEndpointRequest](src/AmazonOpensearch/Requests/Es/UpdateVpcEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVpcEndpointResponse](src/AmazonOpensearch/Models/UpdateVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateVpcEndpointError](src/AmazonOpensearch/Errors/UpdateVpcEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpgradeElasticsearchDomainResponse&gt; UpgradeElasticsearchDomain(UpgradeElasticsearchDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to either upgrade your domain or perform an Upgrade eligibility check to a compatible Elasticsearch version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Es.UpgradeElasticsearchDomain(new UpgradeElasticsearchDomainRequest());
    // TODO: Handle 'response' of type UpgradeElasticsearchDomainResponse
}
catch (ApiException<UpgradeElasticsearchDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpgradeElasticsearchDomainRequest](src/AmazonOpensearch/Requests/Es/UpgradeElasticsearchDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpgradeElasticsearchDomainResponse](src/AmazonOpensearch/Models/UpgradeElasticsearchDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpgradeElasticsearchDomainError](src/AmazonOpensearch/Errors/UpgradeElasticsearchDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IndexApi

> Source: [IndexApi](src/AmazonOpensearch/Api/IndexApi.cs)

<details>
<summary><code>Task&lt;CreateIndexResponse&gt; CreateIndex(CreateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an OpenSearch index with optional automatic semantic enrichment for specified text fields. Automatic semantic enrichment enables semantic search capabilities without requiring machine learning expertise, improving search relevance by up to 20% by understanding search intent and contextual meaning beyond keyword matching. The semantic enrichment process has zero impact on search latency as sparse encodings are stored directly within the index during indexing. For more information, see Automatic semantic enrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IndexApi.CreateIndex(new CreateIndexOperationRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type CreateIndexResponse
}
catch (ApiException<CreateIndexError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIndexOperationRequest](src/AmazonOpensearch/Requests/IndexApi/CreateIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateIndexResponse](src/AmazonOpensearch/Models/CreateIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateIndexError](src/AmazonOpensearch/Errors/CreateIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateIndexAmazonOpenSearchServiceIndexApi(CreateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an index within an OpenSearch Serverless collection. Unlike other OpenSearch indexes, indexes created by this API are automatically configured to conduct automatic semantic enrichment ingestion and search. For more information, see About automatic semantic enrichment in the OpenSearch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexApi.CreateIndexAmazonOpenSearchServiceIndexApi(
        new CreateIndexAmazonOpenSearchServiceIndexApiRequest
        {
            XAmzTarget = XAmzTargetAmazonOpenSearchServiceIndexApi.OpenSearchServerlessCreateIndex,
        });
}
catch (ApiException<CreateIndexAmazonOpenSearchServiceIndexApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIndexAmazonOpenSearchServiceIndexApiRequest](src/AmazonOpensearch/Requests/IndexApi/CreateIndexAmazonOpenSearchServiceIndexApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateIndexAmazonOpenSearchServiceIndexApiError](src/AmazonOpensearch/Errors/CreateIndexAmazonOpenSearchServiceIndexApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteIndexResponse&gt; DeleteIndex(DeleteIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch index. This operation permanently removes the index and cannot be undone.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IndexApi.DeleteIndex(new DeleteIndexOperationRequest
    {
        DomainName = "some example string",
        IndexName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteIndexResponse
}
catch (ApiException<DeleteIndexError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIndexOperationRequest](src/AmazonOpensearch/Requests/IndexApi/DeleteIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteIndexResponse](src/AmazonOpensearch/Models/DeleteIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteIndexError](src/AmazonOpensearch/Errors/DeleteIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIndexAmazonOpenSearchServiceIndexApi(DeleteIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an index from an OpenSearch Serverless collection. Be aware that the index might be configured to conduct automatic semantic enrichment ingestion and search. For more information, see About automatic semantic enrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexApi.DeleteIndexAmazonOpenSearchServiceIndexApi(
        new DeleteIndexAmazonOpenSearchServiceIndexApiRequest
        {
            XAmzTarget = XAmzTargetDeleteIndex.OpenSearchServerlessDeleteIndex,
        });
}
catch (ApiException<DeleteIndexAmazonOpenSearchServiceIndexApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIndexAmazonOpenSearchServiceIndexApiRequest](src/AmazonOpensearch/Requests/IndexApi/DeleteIndexAmazonOpenSearchServiceIndexApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteIndexAmazonOpenSearchServiceIndexApiError](src/AmazonOpensearch/Errors/DeleteIndexAmazonOpenSearchServiceIndexApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIndexResponse&gt; GetIndex(GetIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an OpenSearch index including its schema and semantic enrichment configuration. Use this operation to view the current index structure and semantic search settings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IndexApi.GetIndex(new GetIndexOperationRequest
    {
        DomainName = "some example string",
        IndexName = "some example string",
    });
    // TODO: Handle 'response' of type GetIndexResponse
}
catch (ApiException<GetIndexError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIndexOperationRequest](src/AmazonOpensearch/Requests/IndexApi/GetIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIndexResponse](src/AmazonOpensearch/Models/GetIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetIndexError](src/AmazonOpensearch/Errors/GetIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIndexAmazonOpenSearchServiceIndexApi(GetIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an index in an OpenSearch Serverless collection, including its schema definition. The index might be configured to conduct automatic semantic enrichment ingestion and search. For more information, see About automatic semantic enrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexApi.GetIndexAmazonOpenSearchServiceIndexApi(new GetIndexAmazonOpenSearchServiceIndexApiRequest
    {
        XAmzTarget = XAmzTargetGetIndex.OpenSearchServerlessGetIndex,
    });
}
catch (ApiException<GetIndexAmazonOpenSearchServiceIndexApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIndexAmazonOpenSearchServiceIndexApiRequest](src/AmazonOpensearch/Requests/IndexApi/GetIndexAmazonOpenSearchServiceIndexApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetIndexAmazonOpenSearchServiceIndexApiError](src/AmazonOpensearch/Errors/GetIndexAmazonOpenSearchServiceIndexApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateIndexResponse&gt; UpdateIndex(UpdateIndexOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing OpenSearch index schema and semantic enrichment configuration. This operation allows modification of field mappings and semantic search settings for text fields. Changes to semantic enrichment configuration will apply to newly ingested documents.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.IndexApi.UpdateIndex(new UpdateIndexOperationRequest
    {
        DomainName = "some example string",
        IndexName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateIndexResponse
}
catch (ApiException<UpdateIndexError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIndexOperationRequest](src/AmazonOpensearch/Requests/IndexApi/UpdateIndexOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateIndexResponse](src/AmazonOpensearch/Models/UpdateIndexResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateIndexError](src/AmazonOpensearch/Errors/UpdateIndexError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateIndexAmazonOpenSearchServiceIndexApi(UpdateIndexAmazonOpenSearchServiceIndexApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing index in an OpenSearch Serverless collection. This operation allows you to modify the index schema, including adding new fields or changing field mappings. You can also enable automatic semantic enrichment ingestion and search. For more information, see About automatic semantic enrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexApi.UpdateIndexAmazonOpenSearchServiceIndexApi(
        new UpdateIndexAmazonOpenSearchServiceIndexApiRequest
        {
            XAmzTarget = XAmzTargetUpdateIndex.OpenSearchServerlessUpdateIndex,
        });
}
catch (ApiException<UpdateIndexAmazonOpenSearchServiceIndexApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIndexAmazonOpenSearchServiceIndexApiRequest](src/AmazonOpensearch/Requests/IndexApi/UpdateIndexAmazonOpenSearchServiceIndexApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateIndexAmazonOpenSearchServiceIndexApiError](src/AmazonOpensearch/Errors/UpdateIndexAmazonOpenSearchServiceIndexApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IngestionJob

> Source: [IngestionJob](src/AmazonOpensearch/Api/IngestionJob.cs)

<details>
<summary><code>Task CancelIngestionJob(CancelIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress ingestion job. Documents that were already indexed before the cancellation remain in the index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionJob.CancelIngestionJob(new CancelIngestionJobOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceIngestionJobApi.OpenSearchServerlessCancelIngestionJob,
    });
}
catch (ApiException<CancelIngestionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelIngestionJobOperationRequest](src/AmazonOpensearch/Requests/IngestionJob/CancelIngestionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CancelIngestionJobError](src/AmazonOpensearch/Errors/CancelIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateIngestionJob(CreateIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an ingestion job that performs a one-time bulk ingestion of data from an Amazon S3 bucket into an index in an OpenSearch Serverless collection. An ingestion job scans the source bucket, indexes the documents it finds, and then completes. To continuously ingest new data as it arrives, use CreateIngestionStream instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionJob.CreateIngestionJob(new CreateIngestionJobOperationRequest
    {
        XAmzTarget = XAmzTargetCreateIngestionJob.OpenSearchServerlessCreateIngestionJob,
    });
}
catch (ApiException<CreateIngestionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIngestionJobOperationRequest](src/AmazonOpensearch/Requests/IngestionJob/CreateIngestionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateIngestionJobError](src/AmazonOpensearch/Errors/CreateIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIngestionJob(GetIngestionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an ingestion job, including its configuration, status, and processing state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionJob.GetIngestionJob(new GetIngestionJobOperationRequest
    {
        XAmzTarget = XAmzTargetGetIngestionJob.OpenSearchServerlessGetIngestionJob,
    });
}
catch (ApiException<GetIngestionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIngestionJobOperationRequest](src/AmazonOpensearch/Requests/IngestionJob/GetIngestionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetIngestionJobError](src/AmazonOpensearch/Errors/GetIngestionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIngestionJobs(ListIngestionJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ingestion jobs in a collection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionJob.ListIngestionJobs(new ListIngestionJobsOperationRequest
    {
        XAmzTarget = XAmzTargetListIngestionJobs.OpenSearchServerlessListIngestionJobs,
    });
}
catch (ApiException<ListIngestionJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIngestionJobsOperationRequest](src/AmazonOpensearch/Requests/IngestionJob/ListIngestionJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListIngestionJobsError](src/AmazonOpensearch/Errors/ListIngestionJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IngestionStream

> Source: [IngestionStream](src/AmazonOpensearch/Api/IngestionStream.cs)

<details>
<summary><code>Task CreateIngestionStream(CreateIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an ingestion stream that continuously ingests data from an Amazon S3 bucket into an index in an OpenSearch Serverless collection. An ingestion stream processes Amazon S3 event notifications delivered to an Amazon SQS queue and ingests new objects as they arrive. The stream continues to ingest data until you delete it. To perform a one-time bulk ingestion instead, use CreateIngestionJob.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionStream.CreateIngestionStream(new CreateIngestionStreamOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceIngestionStreamApi.OpenSearchServerlessCreateIngestionStream,
    });
}
catch (ApiException<CreateIngestionStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIngestionStreamOperationRequest](src/AmazonOpensearch/Requests/IngestionStream/CreateIngestionStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateIngestionStreamError](src/AmazonOpensearch/Errors/CreateIngestionStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIngestionStream(DeleteIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an ingestion stream. Documents that were already indexed by the stream remain in the index.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionStream.DeleteIngestionStream(new DeleteIngestionStreamOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteIngestionStream.OpenSearchServerlessDeleteIngestionStream,
    });
}
catch (ApiException<DeleteIngestionStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIngestionStreamOperationRequest](src/AmazonOpensearch/Requests/IngestionStream/DeleteIngestionStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteIngestionStreamError](src/AmazonOpensearch/Errors/DeleteIngestionStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIngestionStream(GetIngestionStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an ingestion stream, including its configuration, status, and processing state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionStream.GetIngestionStream(new GetIngestionStreamOperationRequest
    {
        XAmzTarget = XAmzTargetGetIngestionStream.OpenSearchServerlessGetIngestionStream,
    });
}
catch (ApiException<GetIngestionStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIngestionStreamOperationRequest](src/AmazonOpensearch/Requests/IngestionStream/GetIngestionStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetIngestionStreamError](src/AmazonOpensearch/Errors/GetIngestionStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIngestionStreams(ListIngestionStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of ingestion streams in a collection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IngestionStream.ListIngestionStreams(new ListIngestionStreamsOperationRequest
    {
        XAmzTarget = XAmzTargetListIngestionStreams.OpenSearchServerlessListIngestionStreams,
    });
}
catch (ApiException<ListIngestionStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIngestionStreamsOperationRequest](src/AmazonOpensearch/Requests/IngestionStream/ListIngestionStreamsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListIngestionStreamsError](src/AmazonOpensearch/Errors/ListIngestionStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LifecyclePolicy

> Source: [LifecyclePolicy](src/AmazonOpensearch/Api/LifecyclePolicy.cs)

<details>
<summary><code>Task BatchGetLifecyclePolicy(BatchGetLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one or more configured OpenSearch Serverless lifecycle policies. For more information, see Viewing data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecyclePolicy.BatchGetLifecyclePolicy(new BatchGetLifecyclePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceLifecyclePolicyApi.OpenSearchServerlessBatchGetLifecyclePolicy,
    });
}
catch (ApiException<BatchGetLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetLifecyclePolicyOperationRequest](src/AmazonOpensearch/Requests/LifecyclePolicy/BatchGetLifecyclePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[BatchGetLifecyclePolicyError](src/AmazonOpensearch/Errors/BatchGetLifecyclePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateLifecyclePolicy(CreateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a lifecyle policy to be applied to OpenSearch Serverless indexes. Lifecycle policies define the number of days or hours to retain the data on an OpenSearch Serverless index. For more information, see Creating data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecyclePolicy.CreateLifecyclePolicy(new CreateLifecyclePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetCreateLifecyclePolicy.OpenSearchServerlessCreateLifecyclePolicy,
    });
}
catch (ApiException<CreateLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLifecyclePolicyOperationRequest](src/AmazonOpensearch/Requests/LifecyclePolicy/CreateLifecyclePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateLifecyclePolicyError](src/AmazonOpensearch/Errors/CreateLifecyclePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLifecyclePolicy(DeleteLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch Serverless lifecycle policy. For more information, see Deleting data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecyclePolicy.DeleteLifecyclePolicy(new DeleteLifecyclePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLifecyclePolicy.OpenSearchServerlessDeleteLifecyclePolicy,
    });
}
catch (ApiException<DeleteLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLifecyclePolicyOperationRequest](src/AmazonOpensearch/Requests/LifecyclePolicy/DeleteLifecyclePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteLifecyclePolicyError](src/AmazonOpensearch/Errors/DeleteLifecyclePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLifecyclePolicies(ListLifecyclePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of OpenSearch Serverless lifecycle policies. For more information, see Viewing data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecyclePolicy.ListLifecyclePolicies(new ListLifecyclePoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetListLifecyclePolicies.OpenSearchServerlessListLifecyclePolicies,
    });
}
catch (ApiException<ListLifecyclePoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLifecyclePoliciesOperationRequest](src/AmazonOpensearch/Requests/LifecyclePolicy/ListLifecyclePoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListLifecyclePoliciesError](src/AmazonOpensearch/Errors/ListLifecyclePoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLifecyclePolicy(UpdateLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an OpenSearch Serverless access policy. For more information, see Updating data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LifecyclePolicy.UpdateLifecyclePolicy(new UpdateLifecyclePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLifecyclePolicy.OpenSearchServerlessUpdateLifecyclePolicy,
    });
}
catch (ApiException<UpdateLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLifecyclePolicyOperationRequest](src/AmazonOpensearch/Requests/LifecyclePolicy/UpdateLifecyclePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateLifecyclePolicyError](src/AmazonOpensearch/Errors/UpdateLifecyclePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OpenSearch

> Source: [OpenSearch](src/AmazonOpensearch/Api/OpenSearch.cs)

<details>
<summary><code>Task&lt;AddDirectQueryDataSourceResponse&gt; AddDirectQueryDataSource(AddDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a new data source in Amazon OpenSearch Service so that you can perform direct queries on external data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.AddDirectQueryDataSource(new AddDirectQueryDataSourceRequest());
    // TODO: Handle 'response' of type AddDirectQueryDataSourceResponse
}
catch (ApiException<AddDirectQueryDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddDirectQueryDataSourceRequest](src/AmazonOpensearch/Requests/OpenSearch/AddDirectQueryDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddDirectQueryDataSourceResponse](src/AmazonOpensearch/Models/AddDirectQueryDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AddDirectQueryDataSourceError](src/AmazonOpensearch/Errors/AddDirectQueryDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CancelServiceSoftwareUpdateResponse&gt; CancelServiceSoftwareUpdate(CancelServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels a scheduled service software update for an Amazon OpenSearch Service domain. You can only perform this operation before the AutomatedUpdateDate and when the domain's UpdateStatus is PENDING_UPDATE. For more information, see Service software updates in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CancelServiceSoftwareUpdate(new CancelServiceSoftwareUpdateRequest());
    // TODO: Handle 'response' of type CancelServiceSoftwareUpdateResponse
}
catch (ApiException<CancelServiceSoftwareUpdateError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelServiceSoftwareUpdateRequest](src/AmazonOpensearch/Requests/OpenSearch/CancelServiceSoftwareUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelServiceSoftwareUpdateResponse](src/AmazonOpensearch/Models/CancelServiceSoftwareUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CancelServiceSoftwareUpdateError](src/AmazonOpensearch/Errors/CancelServiceSoftwareUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CompareDomainConfigurationResponse&gt; CompareDomainConfiguration(CompareDomainConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compares the metadata of two domains and reports where they differ. Use this operation to check that a secondary domain is configured consistently with its primary before you rely on it, because replication copies index data but does not copy domain metadata such as index templates, ingest pipelines, or security roles. You choose which categories to compare. The response reports, for each category, how many items match, how many exist on only one domain, and which fields diverge.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CompareDomainConfiguration(new CompareDomainConfigurationRequest());
    // TODO: Handle 'response' of type CompareDomainConfigurationResponse
}
catch (ApiException<CompareDomainConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareDomainConfigurationRequest](src/AmazonOpensearch/Requests/OpenSearch/CompareDomainConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CompareDomainConfigurationResponse](src/AmazonOpensearch/Models/CompareDomainConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CompareDomainConfigurationError](src/AmazonOpensearch/Errors/CompareDomainConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateApplicationResponse&gt; CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an OpenSearch UI application. For more information, see Using the OpenSearch user interface in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CreateApplication(new CreateApplicationRequest());
    // TODO: Handle 'response' of type CreateApplicationResponse
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonOpensearch/Requests/OpenSearch/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApplicationResponse](src/AmazonOpensearch/Models/CreateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonOpensearch/Errors/CreateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDomainResponse&gt; CreateDomain(CreateDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon OpenSearch Service domain. For more information, see Creating and managing Amazon OpenSearch Service domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CreateDomain(new CreateDomainRequest());
    // TODO: Handle 'response' of type CreateDomainResponse
}
catch (ApiException<CreateDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainRequest](src/AmazonOpensearch/Requests/OpenSearch/CreateDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDomainResponse](src/AmazonOpensearch/Models/CreateDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateDomainError](src/AmazonOpensearch/Errors/CreateDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateOutboundConnectionResponse&gt; CreateOutboundConnection(CreateOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cross-cluster search connection from a source Amazon OpenSearch Service domain to a destination domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CreateOutboundConnection(new CreateOutboundConnectionRequest());
    // TODO: Handle 'response' of type CreateOutboundConnectionResponse
}
catch (ApiException<CreateOutboundConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOutboundConnectionRequest](src/AmazonOpensearch/Requests/OpenSearch/CreateOutboundConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateOutboundConnectionResponse](src/AmazonOpensearch/Models/CreateOutboundConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateOutboundConnectionError](src/AmazonOpensearch/Errors/CreateOutboundConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateVpcEndpointResponse&gt; CreateVpcEndpoint2(CreateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Amazon OpenSearch Service-managed VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.CreateVpcEndpoint2(new CreateVpcEndpoint2Request());
    // TODO: Handle 'response' of type CreateVpcEndpointResponse
}
catch (ApiException<CreateVpcEndpoint2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVpcEndpoint2Request](src/AmazonOpensearch/Requests/OpenSearch/CreateVpcEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateVpcEndpointResponse](src/AmazonOpensearch/Models/CreateVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateVpcEndpoint2Error](src/AmazonOpensearch/Errors/CreateVpcEndpoint2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified OpenSearch application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteApplication(new DeleteApplicationRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonOpensearch/Requests/OpenSearch/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonOpensearch/Errors/DeleteApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteDirectQueryDataSource(DeleteDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously configured direct query data source from Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteDirectQueryDataSource(new DeleteDirectQueryDataSourceRequest
    {
        DataSourceName = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteDirectQueryDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDirectQueryDataSourceRequest](src/AmazonOpensearch/Requests/OpenSearch/DeleteDirectQueryDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteDirectQueryDataSourceError](src/AmazonOpensearch/Errors/DeleteDirectQueryDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDomainResponse&gt; DeleteDomain(DeleteDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon OpenSearch Service domain and all of its data. You can't recover a domain after you delete it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteDomain(new DeleteDomainRequest { DomainName = "some example string" });
    // TODO: Handle 'response' of type DeleteDomainResponse
}
catch (ApiException<DeleteDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainRequest](src/AmazonOpensearch/Requests/OpenSearch/DeleteDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDomainResponse](src/AmazonOpensearch/Models/DeleteDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainError](src/AmazonOpensearch/Errors/DeleteDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteInboundConnectionResponse&gt; DeleteInboundConnection(DeleteInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination Amazon OpenSearch Service domain owner to delete an existing inbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteInboundConnection(new DeleteInboundConnectionRequest
    {
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteInboundConnectionResponse
}
catch (ApiException<DeleteInboundConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInboundConnectionRequest](src/AmazonOpensearch/Requests/OpenSearch/DeleteInboundConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteInboundConnectionResponse](src/AmazonOpensearch/Models/DeleteInboundConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteInboundConnectionError](src/AmazonOpensearch/Errors/DeleteInboundConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteOutboundConnectionResponse&gt; DeleteOutboundConnection(DeleteOutboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the source Amazon OpenSearch Service domain owner to delete an existing outbound cross-cluster search connection. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteOutboundConnection(new DeleteOutboundConnectionRequest
    {
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteOutboundConnectionResponse
}
catch (ApiException<DeleteOutboundConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOutboundConnectionRequest](src/AmazonOpensearch/Requests/OpenSearch/DeleteOutboundConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteOutboundConnectionResponse](src/AmazonOpensearch/Models/DeleteOutboundConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteOutboundConnectionError](src/AmazonOpensearch/Errors/DeleteOutboundConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteVpcEndpointResponse&gt; DeleteVpcEndpoint2(DeleteVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon OpenSearch Service-managed interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DeleteVpcEndpoint2(new DeleteVpcEndpoint2Request
    {
        VpcEndpointId = "some example string",
    });
    // TODO: Handle 'response' of type DeleteVpcEndpointResponse
}
catch (ApiException<DeleteVpcEndpoint2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVpcEndpoint2Request](src/AmazonOpensearch/Requests/OpenSearch/DeleteVpcEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteVpcEndpointResponse](src/AmazonOpensearch/Models/DeleteVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteVpcEndpoint2Error](src/AmazonOpensearch/Errors/DeleteVpcEndpoint2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainResponse&gt; DescribeDomain(DescribeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the domain configuration for the specified Amazon OpenSearch Service domain, including the domain ID, domain service endpoint, and domain ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeDomain(new DescribeDomainRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainResponse
}
catch (ApiException<DescribeDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainResponse](src/AmazonOpensearch/Models/DescribeDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainError](src/AmazonOpensearch/Errors/DescribeDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainsResponse&gt; DescribeDomains(DescribeDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns domain configuration information about the specified Amazon OpenSearch Service domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeDomains(new DescribeDomainsRequest());
    // TODO: Handle 'response' of type DescribeDomainsResponse
}
catch (ApiException<DescribeDomainsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainsResponse](src/AmazonOpensearch/Models/DescribeDomainsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainsError](src/AmazonOpensearch/Errors/DescribeDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInboundConnectionsResponse&gt; DescribeInboundConnections(DescribeInboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the inbound cross-cluster search connections for a destination (remote) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeInboundConnections(new DescribeInboundConnectionsRequest());
    // TODO: Handle 'response' of type DescribeInboundConnectionsResponse
}
catch (ApiException<DescribeInboundConnectionsError> ex)
{
    if (ex.Error.TryGetInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInboundConnectionsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeInboundConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInboundConnectionsResponse](src/AmazonOpensearch/Models/DescribeInboundConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeInboundConnectionsError](src/AmazonOpensearch/Errors/DescribeInboundConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInsightDetailsResponse&gt; DescribeInsightDetails(DescribeInsightDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the details of an existing insight for an Amazon OpenSearch Service domain. Returns detailed fields associated with the specified insight, such as text descriptions and metric data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeInsightDetails(new DescribeInsightDetailsRequest());
    // TODO: Handle 'response' of type DescribeInsightDetailsResponse
}
catch (ApiException<DescribeInsightDetailsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInsightDetailsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeInsightDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInsightDetailsResponse](src/AmazonOpensearch/Models/DescribeInsightDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeInsightDetailsError](src/AmazonOpensearch/Errors/DescribeInsightDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeInstanceTypeLimitsResponse&gt; DescribeInstanceTypeLimits(DescribeInstanceTypeLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the instance count, storage, and master node limits for a given OpenSearch or Elasticsearch version and instance type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeInstanceTypeLimits(new DescribeInstanceTypeLimitsRequest
    {
        InstanceType = InstanceTypeDescribeInstanceTypeLimits.M3MediumSearch,
        EngineVersion = "some example string",
    });
    // TODO: Handle 'response' of type DescribeInstanceTypeLimitsResponse
}
catch (ApiException<DescribeInstanceTypeLimitsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInstanceTypeLimitsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeInstanceTypeLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeInstanceTypeLimitsResponse](src/AmazonOpensearch/Models/DescribeInstanceTypeLimitsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeInstanceTypeLimitsError](src/AmazonOpensearch/Errors/DescribeInstanceTypeLimitsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeOutboundConnectionsResponse&gt; DescribeOutboundConnections(DescribeOutboundConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the outbound cross-cluster connections for a local (source) Amazon OpenSearch Service domain. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeOutboundConnections(new DescribeOutboundConnectionsRequest());
    // TODO: Handle 'response' of type DescribeOutboundConnectionsResponse
}
catch (ApiException<DescribeOutboundConnectionsError> ex)
{
    if (ex.Error.TryGetInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOutboundConnectionsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeOutboundConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeOutboundConnectionsResponse](src/AmazonOpensearch/Models/DescribeOutboundConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeOutboundConnectionsError](src/AmazonOpensearch/Errors/DescribeOutboundConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReservedInstanceOfferingsResponse&gt; DescribeReservedInstanceOfferings(DescribeReservedInstanceOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the available Amazon OpenSearch Service Reserved Instance offerings for a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeReservedInstanceOfferings(
        new DescribeReservedInstanceOfferingsRequest());
    // TODO: Handle 'response' of type DescribeReservedInstanceOfferingsResponse
}
catch (ApiException<DescribeReservedInstanceOfferingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedInstanceOfferingsRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeReservedInstanceOfferingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReservedInstanceOfferingsResponse](src/AmazonOpensearch/Models/DescribeReservedInstanceOfferingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedInstanceOfferingsError](src/AmazonOpensearch/Errors/DescribeReservedInstanceOfferingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReservedInstancesResponse&gt; DescribeReservedInstances(DescribeReservedInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the Amazon OpenSearch Service instances that you have reserved in a given Region. For more information, see Reserved Instances in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeReservedInstances(new DescribeReservedInstancesRequest());
    // TODO: Handle 'response' of type DescribeReservedInstancesResponse
}
catch (ApiException<DescribeReservedInstancesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedInstancesRequest](src/AmazonOpensearch/Requests/OpenSearch/DescribeReservedInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReservedInstancesResponse](src/AmazonOpensearch/Models/DescribeReservedInstancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedInstancesError](src/AmazonOpensearch/Errors/DescribeReservedInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeVpcEndpointsResponse&gt; DescribeVpcEndpoints2(DescribeVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more Amazon OpenSearch Service-managed VPC endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.DescribeVpcEndpoints2(new DescribeVpcEndpoints2Request());
    // TODO: Handle 'response' of type DescribeVpcEndpointsResponse
}
catch (ApiException<DescribeVpcEndpoints2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeVpcEndpoints2Request](src/AmazonOpensearch/Requests/OpenSearch/DescribeVpcEndpoints2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeVpcEndpointsResponse](src/AmazonOpensearch/Models/DescribeVpcEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeVpcEndpoints2Error](src/AmazonOpensearch/Errors/DescribeVpcEndpoints2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApplicationResponse&gt; GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the configuration and status of an existing OpenSearch application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.GetApplication(new GetApplicationRequest { Id = "some example string" });
    // TODO: Handle 'response' of type GetApplicationResponse
}
catch (ApiException<GetApplicationError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRequest](src/AmazonOpensearch/Requests/OpenSearch/GetApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApplicationResponse](src/AmazonOpensearch/Models/GetApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetApplicationError](src/AmazonOpensearch/Errors/GetApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCompatibleVersionsResponse&gt; GetCompatibleVersions(GetCompatibleVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a map of OpenSearch or Elasticsearch versions and the versions you can upgrade them to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.GetCompatibleVersions(new GetCompatibleVersionsRequest());
    // TODO: Handle 'response' of type GetCompatibleVersionsResponse
}
catch (ApiException<GetCompatibleVersionsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCompatibleVersionsRequest](src/AmazonOpensearch/Requests/OpenSearch/GetCompatibleVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCompatibleVersionsResponse](src/AmazonOpensearch/Models/GetCompatibleVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetCompatibleVersionsError](src/AmazonOpensearch/Errors/GetCompatibleVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDefaultApplicationSettingResponse&gt; GetDefaultApplicationSetting(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the ARN of the current default application. If the default application isn't set, the operation returns a resource not found error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.GetDefaultApplicationSetting();
    // TODO: Handle 'response' of type GetDefaultApplicationSettingResponse
}
catch (ApiException<GetDefaultApplicationSettingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDefaultApplicationSettingResponse](src/AmazonOpensearch/Models/GetDefaultApplicationSettingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetDefaultApplicationSettingError](src/AmazonOpensearch/Errors/GetDefaultApplicationSettingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDirectQueryDataSourceResponse&gt; GetDirectQueryDataSource(GetDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed configuration information for a specific direct query data source in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.GetDirectQueryDataSource(new GetDirectQueryDataSourceRequest
    {
        DataSourceName = "some example string",
    });
    // TODO: Handle 'response' of type GetDirectQueryDataSourceResponse
}
catch (ApiException<GetDirectQueryDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDirectQueryDataSourceRequest](src/AmazonOpensearch/Requests/OpenSearch/GetDirectQueryDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDirectQueryDataSourceResponse](src/AmazonOpensearch/Models/GetDirectQueryDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetDirectQueryDataSourceError](src/AmazonOpensearch/Errors/GetDirectQueryDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMigrationResponse&gt; GetMigration(GetMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current status and progress of a migration job, including the number of exported and imported objects and error details if the migration failed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.GetMigration(new GetMigrationRequest
    {
        MigrationId = "some example string",
    });
    // TODO: Handle 'response' of type GetMigrationResponse
}
catch (ApiException<GetMigrationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMigrationRequest](src/AmazonOpensearch/Requests/OpenSearch/GetMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMigrationResponse](src/AmazonOpensearch/Models/GetMigrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetMigrationError](src/AmazonOpensearch/Errors/GetMigrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InsightFeedbackResponse&gt; InsightFeedback(InsightFeedbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits feedback for an existing insight in an Amazon OpenSearch Service domain. Allows users to provide a thumbs up or thumbs down rating and optional text feedback for a specific insight.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.InsightFeedback(new InsightFeedbackRequest());
    // TODO: Handle 'response' of type InsightFeedbackResponse
}
catch (ApiException<InsightFeedbackError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InsightFeedbackRequest](src/AmazonOpensearch/Requests/OpenSearch/InsightFeedbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InsightFeedbackResponse](src/AmazonOpensearch/Models/InsightFeedbackResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[InsightFeedbackError](src/AmazonOpensearch/Errors/InsightFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsResponse&gt; ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all OpenSearch applications under your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListApplications(new ListApplicationsRequest());
    // TODO: Handle 'response' of type ListApplicationsResponse
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonOpensearch/Requests/OpenSearch/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsResponse](src/AmazonOpensearch/Models/ListApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonOpensearch/Errors/ListApplicationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDirectQueryDataSourcesResponse&gt; ListDirectQueryDataSources(ListDirectQueryDataSourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists an inventory of all the direct query data sources that you have configured within Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListDirectQueryDataSources(new ListDirectQueryDataSourcesRequest());
    // TODO: Handle 'response' of type ListDirectQueryDataSourcesResponse
}
catch (ApiException<ListDirectQueryDataSourcesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDirectQueryDataSourcesRequest](src/AmazonOpensearch/Requests/OpenSearch/ListDirectQueryDataSourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDirectQueryDataSourcesResponse](src/AmazonOpensearch/Models/ListDirectQueryDataSourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDirectQueryDataSourcesError](src/AmazonOpensearch/Errors/ListDirectQueryDataSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInsightsResponse&gt; ListInsights(ListInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists insights for an Amazon OpenSearch Service domain or Amazon Web Services account. Returns a paginated list of insights based on the specified entity, filters, time range, and sort order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListInsights(new ListInsightsRequest());
    // TODO: Handle 'response' of type ListInsightsResponse
}
catch (ApiException<ListInsightsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInsightsRequest](src/AmazonOpensearch/Requests/OpenSearch/ListInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInsightsResponse](src/AmazonOpensearch/Models/ListInsightsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListInsightsError](src/AmazonOpensearch/Errors/ListInsightsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInstanceTypeDetailsResponse&gt; ListInstanceTypeDetails(ListInstanceTypeDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all instance types and available features for a given OpenSearch or Elasticsearch version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListInstanceTypeDetails(new ListInstanceTypeDetailsRequest
    {
        EngineVersion = "some example string",
    });
    // TODO: Handle 'response' of type ListInstanceTypeDetailsResponse
}
catch (ApiException<ListInstanceTypeDetailsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstanceTypeDetailsRequest](src/AmazonOpensearch/Requests/OpenSearch/ListInstanceTypeDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInstanceTypeDetailsResponse](src/AmazonOpensearch/Models/ListInstanceTypeDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListInstanceTypeDetailsError](src/AmazonOpensearch/Errors/ListInstanceTypeDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMigrationsResponse&gt; ListMigrations(ListMigrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists migration jobs for an Amazon OpenSearch Service application. You can filter results by migration status. Use pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListMigrations(new ListMigrationsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListMigrationsResponse
}
catch (ApiException<ListMigrationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMigrationsRequest](src/AmazonOpensearch/Requests/OpenSearch/ListMigrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMigrationsResponse](src/AmazonOpensearch/Models/ListMigrationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListMigrationsError](src/AmazonOpensearch/Errors/ListMigrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVersionsResponse&gt; ListVersions(ListVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all versions of OpenSearch and Elasticsearch that Amazon OpenSearch Service supports.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListVersions(new ListVersionsRequest());
    // TODO: Handle 'response' of type ListVersionsResponse
}
catch (ApiException<ListVersionsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVersionsRequest](src/AmazonOpensearch/Requests/OpenSearch/ListVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVersionsResponse](src/AmazonOpensearch/Models/ListVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVersionsError](src/AmazonOpensearch/Errors/ListVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListVpcEndpointsResponse&gt; ListVpcEndpoints2(ListVpcEndpoints2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all Amazon OpenSearch Service-managed VPC endpoints in the current Amazon Web Services account and Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.ListVpcEndpoints2(new ListVpcEndpoints2Request());
    // TODO: Handle 'response' of type ListVpcEndpointsResponse
}
catch (ApiException<ListVpcEndpoints2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVpcEndpoints2Request](src/AmazonOpensearch/Requests/OpenSearch/ListVpcEndpoints2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListVpcEndpointsResponse](src/AmazonOpensearch/Models/ListVpcEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListVpcEndpoints2Error](src/AmazonOpensearch/Errors/ListVpcEndpoints2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PurchaseReservedInstanceOfferingResponse&gt; PurchaseReservedInstanceOffering(PurchaseReservedInstanceOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to purchase Amazon OpenSearch Service Reserved Instances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.PurchaseReservedInstanceOffering(
        new PurchaseReservedInstanceOfferingRequest());
    // TODO: Handle 'response' of type PurchaseReservedInstanceOfferingResponse
}
catch (ApiException<PurchaseReservedInstanceOfferingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseReservedInstanceOfferingRequest](src/AmazonOpensearch/Requests/OpenSearch/PurchaseReservedInstanceOfferingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurchaseReservedInstanceOfferingResponse](src/AmazonOpensearch/Models/PurchaseReservedInstanceOfferingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[PurchaseReservedInstanceOfferingError](src/AmazonOpensearch/Errors/PurchaseReservedInstanceOfferingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutDefaultApplicationSettingResponse&gt; PutDefaultApplicationSetting(PutDefaultApplicationSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the default application to the application with the specified ARN. To remove the default application, use the GetDefaultApplicationSetting operation to get the current default and then call the PutDefaultApplicationSetting with the current applications ARN and the setAsDefault parameter set to false.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.PutDefaultApplicationSetting(new PutDefaultApplicationSettingRequest());
    // TODO: Handle 'response' of type PutDefaultApplicationSettingResponse
}
catch (ApiException<PutDefaultApplicationSettingError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDefaultApplicationSettingRequest](src/AmazonOpensearch/Requests/OpenSearch/PutDefaultApplicationSettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutDefaultApplicationSettingResponse](src/AmazonOpensearch/Models/PutDefaultApplicationSettingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[PutDefaultApplicationSettingError](src/AmazonOpensearch/Errors/PutDefaultApplicationSettingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RollbackServiceSoftwareUpdateResponse&gt; RollbackServiceSoftwareUpdate(RollbackServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rolls back a service software update for a domain to the previous version. For more information, see Service software updates in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.RollbackServiceSoftwareUpdate(new RollbackServiceSoftwareUpdateRequest());
    // TODO: Handle 'response' of type RollbackServiceSoftwareUpdateResponse
}
catch (ApiException<RollbackServiceSoftwareUpdateError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackServiceSoftwareUpdateRequest](src/AmazonOpensearch/Requests/OpenSearch/RollbackServiceSoftwareUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RollbackServiceSoftwareUpdateResponse](src/AmazonOpensearch/Models/RollbackServiceSoftwareUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RollbackServiceSoftwareUpdateError](src/AmazonOpensearch/Errors/RollbackServiceSoftwareUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartMigrationResponse&gt; StartMigration(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a migration job to migrate saved objects from a data source to an Amazon OpenSearch Service application workspace. Saved objects include dashboards, visualizations, index patterns, and searches. You can specify export filters to control the scope of the migration and a conflict resolution strategy for handling existing objects in the target workspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.StartMigration(new StartMigrationRequest());
    // TODO: Handle 'response' of type StartMigrationResponse
}
catch (ApiException<StartMigrationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMigrationRequest](src/AmazonOpensearch/Requests/OpenSearch/StartMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartMigrationResponse](src/AmazonOpensearch/Models/StartMigrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StartMigrationError](src/AmazonOpensearch/Errors/StartMigrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartServiceSoftwareUpdateResponse&gt; StartServiceSoftwareUpdate(StartServiceSoftwareUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Schedules a service software update for an Amazon OpenSearch Service domain. For more information, see Service software updates in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.StartServiceSoftwareUpdate(new StartServiceSoftwareUpdateRequest());
    // TODO: Handle 'response' of type StartServiceSoftwareUpdateResponse
}
catch (ApiException<StartServiceSoftwareUpdateError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartServiceSoftwareUpdateRequest](src/AmazonOpensearch/Requests/OpenSearch/StartServiceSoftwareUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartServiceSoftwareUpdateResponse](src/AmazonOpensearch/Models/StartServiceSoftwareUpdateResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StartServiceSoftwareUpdateError](src/AmazonOpensearch/Errors/StartServiceSoftwareUpdateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateApplicationResponse&gt; UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration and settings of an existing OpenSearch application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.UpdateApplication(new UpdateApplicationRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateApplicationResponse
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationRequest](src/AmazonOpensearch/Requests/OpenSearch/UpdateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateApplicationResponse](src/AmazonOpensearch/Models/UpdateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonOpensearch/Errors/UpdateApplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDirectQueryDataSourceResponse&gt; UpdateDirectQueryDataSource(UpdateDirectQueryDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration or properties of an existing direct query data source in Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.UpdateDirectQueryDataSource(new UpdateDirectQueryDataSourceRequest
    {
        DataSourceName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDirectQueryDataSourceResponse
}
catch (ApiException<UpdateDirectQueryDataSourceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDirectQueryDataSourceRequest](src/AmazonOpensearch/Requests/OpenSearch/UpdateDirectQueryDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDirectQueryDataSourceResponse](src/AmazonOpensearch/Models/UpdateDirectQueryDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateDirectQueryDataSourceError](src/AmazonOpensearch/Errors/UpdateDirectQueryDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateVpcEndpointResponse&gt; UpdateVpcEndpoint2(UpdateVpcEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an Amazon OpenSearch Service-managed interface VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.UpdateVpcEndpoint2(new UpdateVpcEndpoint2Request());
    // TODO: Handle 'response' of type UpdateVpcEndpointResponse
}
catch (ApiException<UpdateVpcEndpoint2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVpcEndpoint2Request](src/AmazonOpensearch/Requests/OpenSearch/UpdateVpcEndpoint2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateVpcEndpointResponse](src/AmazonOpensearch/Models/UpdateVpcEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateVpcEndpoint2Error](src/AmazonOpensearch/Errors/UpdateVpcEndpoint2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpgradeDomainResponse&gt; UpgradeDomain(UpgradeDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to either upgrade your Amazon OpenSearch Service domain or perform an upgrade eligibility check to a compatible version of OpenSearch or Elasticsearch.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OpenSearch.UpgradeDomain(new UpgradeDomainRequest());
    // TODO: Handle 'response' of type UpgradeDomainResponse
}
catch (ApiException<UpgradeDomainError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpgradeDomainRequest](src/AmazonOpensearch/Requests/OpenSearch/UpgradeDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpgradeDomainResponse](src/AmazonOpensearch/Models/UpgradeDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpgradeDomainError](src/AmazonOpensearch/Errors/UpgradeDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonOpensearch/Api/Operations.cs)

<details>
<summary><code>Task&lt;AcceptInboundConnectionResponse&gt; AcceptInboundConnection(AcceptInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination Amazon OpenSearch Service domain owner to accept an inbound cross-cluster search connection request. For more information, see Cross-cluster search for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptInboundConnection(new AcceptInboundConnectionRequest
    {
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type AcceptInboundConnectionResponse
}
catch (ApiException<AcceptInboundConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInboundConnectionRequest](src/AmazonOpensearch/Requests/Operations/AcceptInboundConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptInboundConnectionResponse](src/AmazonOpensearch/Models/AcceptInboundConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AcceptInboundConnectionError](src/AmazonOpensearch/Errors/AcceptInboundConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AcceptInboundCrossClusterSearchConnectionResponse&gt; AcceptInboundCrossClusterSearchConnection2(AcceptInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination domain owner to accept an inbound cross-cluster search connection request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptInboundCrossClusterSearchConnection2(
        new AcceptInboundCrossClusterSearchConnection2Request
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type AcceptInboundCrossClusterSearchConnectionResponse
}
catch (ApiException<AcceptInboundCrossClusterSearchConnection2Error> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptInboundCrossClusterSearchConnection2Request](src/AmazonOpensearch/Requests/Operations/AcceptInboundCrossClusterSearchConnection2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptInboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/AcceptInboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AcceptInboundCrossClusterSearchConnection2Error](src/AmazonOpensearch/Errors/AcceptInboundCrossClusterSearchConnection2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AttachDataSourceResponse&gt; AttachDataSource(AttachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a data source to an OpenSearch application. The data source must be an Amazon OpenSearch Service domain. If both the application and the data source are active, the attachment completes immediately with a status of ATTACHED. Otherwise, the operation returns PENDING and completes the attachment automatically once both become active. If the attachment cannot be completed, its status becomes FAILED. This operation is idempotent: If the data source is already attached or pending, the operation returns the existing attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AttachDataSource(new AttachDataSourceRequest { Id = "some example string" });
    // TODO: Handle 'response' of type AttachDataSourceResponse
}
catch (ApiException<AttachDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AttachDataSourceRequest](src/AmazonOpensearch/Requests/Operations/AttachDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AttachDataSourceResponse](src/AmazonOpensearch/Models/AttachDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AttachDataSourceError](src/AmazonOpensearch/Errors/AttachDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetEffectiveLifecyclePolicy(BatchGetEffectiveLifecyclePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of successful and failed retrievals for the OpenSearch Serverless indexes. For more information, see Viewing data lifecycle policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BatchGetEffectiveLifecyclePolicy(new BatchGetEffectiveLifecyclePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceOperationsApi.OpenSearchServerlessBatchGetEffectiveLifecyclePolicy,
    });
}
catch (ApiException<BatchGetEffectiveLifecyclePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetEffectiveLifecyclePolicyOperationRequest](src/AmazonOpensearch/Requests/Operations/BatchGetEffectiveLifecyclePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[BatchGetEffectiveLifecyclePolicyError](src/AmazonOpensearch/Errors/BatchGetEffectiveLifecyclePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetVpcEndpoint(BatchGetVpcEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns attributes for one or more VPC endpoints associated with the current account. For more information, see Access Amazon OpenSearch Serverless using an interface endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BatchGetVpcEndpoint(new BatchGetVpcEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetBatchGetVpcEndpoint.OpenSearchServerlessBatchGetVpcEndpoint,
    });
}
catch (ApiException<BatchGetVpcEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetVpcEndpointOperationRequest](src/AmazonOpensearch/Requests/Operations/BatchGetVpcEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[BatchGetVpcEndpointError](src/AmazonOpensearch/Errors/BatchGetVpcEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDataSourceAttachmentResponse&gt; DescribeDataSourceAttachment(DescribeDataSourceAttachmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status and details of a specific data source attachment for an OpenSearch application. Throws a ResourceNotFoundException if no attachment record exists for the specified application and data source combination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeDataSourceAttachment(new DescribeDataSourceAttachmentRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDataSourceAttachmentResponse
}
catch (ApiException<DescribeDataSourceAttachmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDataSourceAttachmentRequest](src/AmazonOpensearch/Requests/Operations/DescribeDataSourceAttachmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDataSourceAttachmentResponse](src/AmazonOpensearch/Models/DescribeDataSourceAttachmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDataSourceAttachmentError](src/AmazonOpensearch/Errors/DescribeDataSourceAttachmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainHealthResponse&gt; DescribeDomainHealth(DescribeDomainHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about domain and node health, the standby Availability Zone, number of nodes per Availability Zone, and shard count per node.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeDomainHealth(new DescribeDomainHealthRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainHealthResponse
}
catch (ApiException<DescribeDomainHealthError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainHealthRequest](src/AmazonOpensearch/Requests/Operations/DescribeDomainHealthRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainHealthResponse](src/AmazonOpensearch/Models/DescribeDomainHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainHealthError](src/AmazonOpensearch/Errors/DescribeDomainHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainNodesResponse&gt; DescribeDomainNodes(DescribeDomainNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about domain and nodes, including data nodes, master nodes, ultrawarm nodes, Availability Zone(s), standby nodes, node configurations, and node states.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeDomainNodes(new DescribeDomainNodesRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainNodesResponse
}
catch (ApiException<DescribeDomainNodesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainNodesRequest](src/AmazonOpensearch/Requests/Operations/DescribeDomainNodesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainNodesResponse](src/AmazonOpensearch/Models/DescribeDomainNodesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainNodesError](src/AmazonOpensearch/Errors/DescribeDomainNodesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDryRunProgressResponse&gt; DescribeDryRunProgress(DescribeDryRunProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the progress of a pre-update dry run analysis on an Amazon OpenSearch Service domain. For more information, see Determining whether a change will cause a blue/green deployment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeDryRunProgress(new DescribeDryRunProgressRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDryRunProgressResponse
}
catch (ApiException<DescribeDryRunProgressError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDryRunProgressRequest](src/AmazonOpensearch/Requests/Operations/DescribeDryRunProgressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDryRunProgressResponse](src/AmazonOpensearch/Models/DescribeDryRunProgressResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDryRunProgressError](src/AmazonOpensearch/Errors/DescribeDryRunProgressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DetachDataSourceResponse&gt; DetachDataSource(DetachDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a data source from an OpenSearch application. The application must be in the ACTIVE state. This operation removes the data source saved object from the application and deletes the attachment record. Throws a ConflictException if the specified data source has a PENDING attachment, and a ResourceNotFoundException if the data source is not currently attached to the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DetachDataSource(new DetachDataSourceRequest { Id = "some example string" });
    // TODO: Handle 'response' of type DetachDataSourceResponse
}
catch (ApiException<DetachDataSourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetachDataSourceRequest](src/AmazonOpensearch/Requests/Operations/DetachDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DetachDataSourceResponse](src/AmazonOpensearch/Models/DetachDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DetachDataSourceError](src/AmazonOpensearch/Errors/DetachDataSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAccountSettings(GetAccountSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns account-level settings related to OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAccountSettings(new GetAccountSettingsRequest
    {
        XAmzTarget = XAmzTargetGetAccountSettings.OpenSearchServerlessGetAccountSettings,
    });
}
catch (ApiException<GetAccountSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountSettingsRequest](src/AmazonOpensearch/Requests/Operations/GetAccountSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetAccountSettingsError](src/AmazonOpensearch/Errors/GetAccountSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDomainMaintenanceStatusResponse&gt; GetDomainMaintenanceStatus(GetDomainMaintenanceStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The status of the maintenance action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDomainMaintenanceStatus(new GetDomainMaintenanceStatusRequest
    {
        DomainName = "some example string",
        MaintenanceId = "some example string",
    });
    // TODO: Handle 'response' of type GetDomainMaintenanceStatusResponse
}
catch (ApiException<GetDomainMaintenanceStatusError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDomainMaintenanceStatusRequest](src/AmazonOpensearch/Requests/Operations/GetDomainMaintenanceStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDomainMaintenanceStatusResponse](src/AmazonOpensearch/Models/GetDomainMaintenanceStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetDomainMaintenanceStatusError](src/AmazonOpensearch/Errors/GetDomainMaintenanceStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackageVersionHistoryResponse&gt; GetPackageVersionHistory(GetPackageVersionHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Amazon OpenSearch Service package versions, along with their creation time, commit message, and plugin properties (if the package is a zip plugin package). For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPackageVersionHistory(new GetPackageVersionHistoryRequest
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type GetPackageVersionHistoryResponse
}
catch (ApiException<GetPackageVersionHistoryError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageVersionHistoryRequest](src/AmazonOpensearch/Requests/Operations/GetPackageVersionHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackageVersionHistoryResponse](src/AmazonOpensearch/Models/GetPackageVersionHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPackageVersionHistoryError](src/AmazonOpensearch/Errors/GetPackageVersionHistoryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsGetPackageVersionHistoryResponse&gt; GetPackageVersionHistory1(GetPackageVersionHistory1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of versions of the package, along with their creation time and commit message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetPackageVersionHistory1(new GetPackageVersionHistory1Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type EsGetPackageVersionHistoryResponse
}
catch (ApiException<GetPackageVersionHistory1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageVersionHistory1Request](src/AmazonOpensearch/Requests/Operations/GetPackageVersionHistory1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsGetPackageVersionHistoryResponse](src/AmazonOpensearch/Models/EsGetPackageVersionHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPackageVersionHistory1Error](src/AmazonOpensearch/Errors/GetPackageVersionHistory1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPoliciesStats(GetPoliciesStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns statistical information about your OpenSearch Serverless access policies, security configurations, and security policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetPoliciesStats(new GetPoliciesStatsRequest
    {
        XAmzTarget = XAmzTargetGetPoliciesStats.OpenSearchServerlessGetPoliciesStats,
    });
}
catch (ApiException<GetPoliciesStatsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPoliciesStatsRequest](src/AmazonOpensearch/Requests/Operations/GetPoliciesStatsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPoliciesStatsError](src/AmazonOpensearch/Errors/GetPoliciesStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSourceAttachmentsResponse&gt; ListDataSourceAttachments(ListDataSourceAttachmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a paginated list of all data source attachments for an OpenSearch application, including attachments in all states (PENDING, ATTACHED, and FAILED).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDataSourceAttachments(new ListDataSourceAttachmentsRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSourceAttachmentsResponse
}
catch (ApiException<ListDataSourceAttachmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSourceAttachmentsRequest](src/AmazonOpensearch/Requests/Operations/ListDataSourceAttachmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSourceAttachmentsResponse](src/AmazonOpensearch/Models/ListDataSourceAttachmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDataSourceAttachmentsError](src/AmazonOpensearch/Errors/ListDataSourceAttachmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainMaintenancesResponse&gt; ListDomainMaintenances(ListDomainMaintenancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list of maintenance actions for the domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDomainMaintenances(new ListDomainMaintenancesRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainMaintenancesResponse
}
catch (ApiException<ListDomainMaintenancesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainMaintenancesRequest](src/AmazonOpensearch/Requests/Operations/ListDomainMaintenancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainMaintenancesResponse](src/AmazonOpensearch/Models/ListDomainMaintenancesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainMaintenancesError](src/AmazonOpensearch/Errors/ListDomainMaintenancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListScheduledActionsResponse&gt; ListScheduledActions(ListScheduledActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of configuration changes that are scheduled for a domain. These changes can be service software updates or blue/green Auto-Tune enhancements.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListScheduledActions(new ListScheduledActionsRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListScheduledActionsResponse
}
catch (ApiException<ListScheduledActionsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScheduledActionsRequest](src/AmazonOpensearch/Requests/Operations/ListScheduledActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListScheduledActionsResponse](src/AmazonOpensearch/Models/ListScheduledActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListScheduledActionsError](src/AmazonOpensearch/Errors/ListScheduledActionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectInboundConnectionResponse&gt; RejectInboundConnection(RejectInboundConnectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the remote Amazon OpenSearch Service domain owner to reject an inbound cross-cluster connection request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectInboundConnection(new RejectInboundConnectionRequest
    {
        ConnectionId = "some example string",
    });
    // TODO: Handle 'response' of type RejectInboundConnectionResponse
}
catch (ApiException<RejectInboundConnectionError> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectInboundConnectionRequest](src/AmazonOpensearch/Requests/Operations/RejectInboundConnectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectInboundConnectionResponse](src/AmazonOpensearch/Models/RejectInboundConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RejectInboundConnectionError](src/AmazonOpensearch/Errors/RejectInboundConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RejectInboundCrossClusterSearchConnectionResponse&gt; RejectInboundCrossClusterSearchConnection2(RejectInboundCrossClusterSearchConnection2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows the destination domain owner to reject an inbound cross-cluster search connection request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RejectInboundCrossClusterSearchConnection2(
        new RejectInboundCrossClusterSearchConnection2Request
        {
            CrossClusterSearchConnectionId = "some example string",
        });
    // TODO: Handle 'response' of type RejectInboundCrossClusterSearchConnectionResponse
}
catch (ApiException<RejectInboundCrossClusterSearchConnection2Error> ex)
{
    if (ex.Error.TryGetDisabledOperationException(out var error))
    {
        // TODO: Handle 'error' of type DisabledOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RejectInboundCrossClusterSearchConnection2Request](src/AmazonOpensearch/Requests/Operations/RejectInboundCrossClusterSearchConnection2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RejectInboundCrossClusterSearchConnectionResponse](src/AmazonOpensearch/Models/RejectInboundCrossClusterSearchConnectionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RejectInboundCrossClusterSearchConnection2Error](src/AmazonOpensearch/Errors/RejectInboundCrossClusterSearchConnection2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDomainMaintenanceResponse&gt; StartDomainMaintenance(StartDomainMaintenanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the node maintenance process on the data node. These processes can include a node reboot, an Opensearch or Elasticsearch process restart, or a Dashboard or Kibana restart.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartDomainMaintenance(new StartDomainMaintenanceRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type StartDomainMaintenanceResponse
}
catch (ApiException<StartDomainMaintenanceError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDomainMaintenanceRequest](src/AmazonOpensearch/Requests/Operations/StartDomainMaintenanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDomainMaintenanceResponse](src/AmazonOpensearch/Models/StartDomainMaintenanceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StartDomainMaintenanceError](src/AmazonOpensearch/Errors/StartDomainMaintenanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates tags with an OpenSearch Serverless resource. For more information, see Tagging Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.OpenSearchServerlessTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonOpensearch/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonOpensearch/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResourceAmazonOpenSearchServiceOperationsApi(TagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags an OpenSearch Ingestion pipeline. For more information, see Tagging Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.TagResourceAmazonOpenSearchServiceOperationsApi(
        new TagResourceAmazonOpenSearchServiceOperationsApiRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceAmazonOpenSearchServiceOperationsApiError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAmazonOpenSearchServiceOperationsApiRequest](src/AmazonOpensearch/Requests/Operations/TagResourceAmazonOpenSearchServiceOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[TagResourceAmazonOpenSearchServiceOperationsApiError](src/AmazonOpensearch/Errors/TagResourceAmazonOpenSearchServiceOperationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag or set of tags from an OpenSearch Serverless resource. For more information, see Tagging Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.OpenSearchServerlessUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonOpensearch/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonOpensearch/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResourceAmazonOpenSearchServiceOperationsApi(UntagResourceAmazonOpenSearchServiceOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from an OpenSearch Ingestion pipeline. For more information, see Tagging Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UntagResourceAmazonOpenSearchServiceOperationsApi(
        new UntagResourceAmazonOpenSearchServiceOperationsApiRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceAmazonOpenSearchServiceOperationsApiError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceAmazonOpenSearchServiceOperationsApiRequest](src/AmazonOpensearch/Requests/Operations/UntagResourceAmazonOpenSearchServiceOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UntagResourceAmazonOpenSearchServiceOperationsApiError](src/AmazonOpensearch/Errors/UntagResourceAmazonOpenSearchServiceOperationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccountSettings(UpdateAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the OpenSearch Serverless settings for the current Amazon Web Services account. For more information, see Managing capacity limits for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateAccountSettings(new UpdateAccountSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAccountSettings.OpenSearchServerlessUpdateAccountSettings,
    });
}
catch (ApiException<UpdateAccountSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountSettingsOperationRequest](src/AmazonOpensearch/Requests/Operations/UpdateAccountSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountSettingsError](src/AmazonOpensearch/Errors/UpdateAccountSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCloneResponse&gt; UpdateClone(UpdateCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Manages a cloned blue/green upgrade that is in progress on a domain. Use it to shift a percentage of search traffic to the cloned cluster, to cut over to the cloned cluster or back to the primary cluster, or to change the retention period. Specify exactly one of TrafficSplitOptions, CutoverOptions, or RetentionOptions in each request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateClone(new UpdateCloneRequest { DomainName = "some example string" });
    // TODO: Handle 'response' of type UpdateCloneResponse
}
catch (ApiException<UpdateCloneError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCloneRequest](src/AmazonOpensearch/Requests/Operations/UpdateCloneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCloneResponse](src/AmazonOpensearch/Models/UpdateCloneResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateCloneError](src/AmazonOpensearch/Errors/UpdateCloneError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateCloneResponse&gt; UpdateClone1(UpdateClone1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Manages a cloned blue/green upgrade that is in progress on a domain. Use it to shift a percentage of search traffic to the cloned cluster, to cut over to the cloned cluster or back to the primary cluster, or to change the retention period. Specify exactly one of TrafficSplitOptions, CutoverOptions, or RetentionOptions in each request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateClone1(new UpdateClone1Request { DomainName = "some example string" });
    // TODO: Handle 'response' of type UpdateCloneResponse
}
catch (ApiException<UpdateClone1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClone1Request](src/AmazonOpensearch/Requests/Operations/UpdateClone1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateCloneResponse](src/AmazonOpensearch/Models/UpdateCloneResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateClone1Error](src/AmazonOpensearch/Errors/UpdateClone1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateScheduledActionResponse&gt; UpdateScheduledAction(UpdateScheduledActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reschedules a planned domain configuration change for a later time. This change can be a scheduled service software update or a blue/green Auto-Tune enhancement.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateScheduledAction(new UpdateScheduledActionRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateScheduledActionResponse
}
catch (ApiException<UpdateScheduledActionError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduledActionRequest](src/AmazonOpensearch/Requests/Operations/UpdateScheduledActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateScheduledActionResponse](src/AmazonOpensearch/Models/UpdateScheduledActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduledActionError](src/AmazonOpensearch/Errors/UpdateScheduledActionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Osis

> Source: [Osis](src/AmazonOpensearch/Api/Osis.cs)

<details>
<summary><code>Task&lt;CreatePipelineResponse&gt; CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an OpenSearch Ingestion pipeline. For more information, see Creating Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.CreatePipeline(new CreatePipelineRequest());
    // TODO: Handle 'response' of type CreatePipelineResponse
}
catch (ApiException<CreatePipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipelineRequest](src/AmazonOpensearch/Requests/Osis/CreatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePipelineResponse](src/AmazonOpensearch/Models/CreatePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreatePipelineError](src/AmazonOpensearch/Errors/CreatePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePipelineEndpointResponse&gt; CreatePipelineEndpoint(CreatePipelineEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a VPC endpoint for an OpenSearch Ingestion pipeline. Pipeline endpoints allow you to ingest data from your VPC into pipelines that you have access to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.CreatePipelineEndpoint(new CreatePipelineEndpointRequest());
    // TODO: Handle 'response' of type CreatePipelineEndpointResponse
}
catch (ApiException<CreatePipelineEndpointError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipelineEndpointRequest](src/AmazonOpensearch/Requests/Osis/CreatePipelineEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePipelineEndpointResponse](src/AmazonOpensearch/Models/CreatePipelineEndpointResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreatePipelineEndpointError](src/AmazonOpensearch/Errors/CreatePipelineEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch Ingestion pipeline. For more information, see Deleting Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.DeletePipeline(new DeletePipelineRequest { PipelineName = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipelineRequest](src/AmazonOpensearch/Requests/Osis/DeletePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeletePipelineError](src/AmazonOpensearch/Errors/DeletePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeletePipelineEndpoint(DeletePipelineEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a VPC endpoint for an OpenSearch Ingestion pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.DeletePipelineEndpoint(new DeletePipelineEndpointRequest
    {
        EndpointId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeletePipelineEndpointError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipelineEndpointRequest](src/AmazonOpensearch/Requests/Osis/DeletePipelineEndpointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeletePipelineEndpointError](src/AmazonOpensearch/Errors/DeletePipelineEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource-based policy from an OpenSearch Ingestion resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.DeleteResourcePolicy(new DeleteResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyRequest](src/AmazonOpensearch/Requests/Osis/DeleteResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonOpensearch/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPipelineResponse&gt; GetPipeline(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about an OpenSearch Ingestion pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.GetPipeline(new GetPipelineRequest { PipelineName = "some example string" });
    // TODO: Handle 'response' of type GetPipelineResponse
}
catch (ApiException<GetPipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineRequest](src/AmazonOpensearch/Requests/Osis/GetPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPipelineResponse](src/AmazonOpensearch/Models/GetPipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPipelineError](src/AmazonOpensearch/Errors/GetPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPipelineBlueprintResponse&gt; GetPipelineBlueprint(GetPipelineBlueprintRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about a specific blueprint for OpenSearch Ingestion. Blueprints are templates for the configuration needed for a CreatePipeline request. For more information, see Using blueprints to create a pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.GetPipelineBlueprint(new GetPipelineBlueprintRequest
    {
        BlueprintName = "some example string",
    });
    // TODO: Handle 'response' of type GetPipelineBlueprintResponse
}
catch (ApiException<GetPipelineBlueprintError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineBlueprintRequest](src/AmazonOpensearch/Requests/Osis/GetPipelineBlueprintRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPipelineBlueprintResponse](src/AmazonOpensearch/Models/GetPipelineBlueprintResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPipelineBlueprintError](src/AmazonOpensearch/Errors/GetPipelineBlueprintError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPipelineChangeProgressResponse&gt; GetPipelineChangeProgress(GetPipelineChangeProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns progress information for the current change happening on an OpenSearch Ingestion pipeline. Currently, this operation only returns information when a pipeline is being created. For more information, see Tracking the status of pipeline creation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.GetPipelineChangeProgress(new GetPipelineChangeProgressRequest
    {
        PipelineName = "some example string",
    });
    // TODO: Handle 'response' of type GetPipelineChangeProgressResponse
}
catch (ApiException<GetPipelineChangeProgressError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineChangeProgressRequest](src/AmazonOpensearch/Requests/Osis/GetPipelineChangeProgressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPipelineChangeProgressResponse](src/AmazonOpensearch/Models/GetPipelineChangeProgressResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPipelineChangeProgressError](src/AmazonOpensearch/Errors/GetPipelineChangeProgressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePolicyResponse&gt; GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the resource-based policy attached to an OpenSearch Ingestion resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.GetResourcePolicy(new GetResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyRequest](src/AmazonOpensearch/Requests/Osis/GetResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePolicyResponse](src/AmazonOpensearch/Models/GetResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonOpensearch/Errors/GetResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelineBlueprintsResponse&gt; ListPipelineBlueprints(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all available blueprints for Data Prepper. For more information, see Using blueprints to create a pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ListPipelineBlueprints();
    // TODO: Handle 'response' of type ListPipelineBlueprintsResponse
}
catch (ApiException<ListPipelineBlueprintsError> ex)
{
    if (ex.Error.TryGetOsisInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type OsisInvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelineBlueprintsResponse](src/AmazonOpensearch/Models/ListPipelineBlueprintsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPipelineBlueprintsError](src/AmazonOpensearch/Errors/ListPipelineBlueprintsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelineEndpointConnectionsResponse&gt; ListPipelineEndpointConnections(ListPipelineEndpointConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the pipeline endpoints connected to pipelines in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ListPipelineEndpointConnections(new ListPipelineEndpointConnectionsRequest());
    // TODO: Handle 'response' of type ListPipelineEndpointConnectionsResponse
}
catch (ApiException<ListPipelineEndpointConnectionsError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelineEndpointConnectionsRequest](src/AmazonOpensearch/Requests/Osis/ListPipelineEndpointConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelineEndpointConnectionsResponse](src/AmazonOpensearch/Models/ListPipelineEndpointConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPipelineEndpointConnectionsError](src/AmazonOpensearch/Errors/ListPipelineEndpointConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelineEndpointsResponse&gt; ListPipelineEndpoints(ListPipelineEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all pipeline endpoints in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ListPipelineEndpoints(new ListPipelineEndpointsRequest());
    // TODO: Handle 'response' of type ListPipelineEndpointsResponse
}
catch (ApiException<ListPipelineEndpointsError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelineEndpointsRequest](src/AmazonOpensearch/Requests/Osis/ListPipelineEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelineEndpointsResponse](src/AmazonOpensearch/Models/ListPipelineEndpointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPipelineEndpointsError](src/AmazonOpensearch/Errors/ListPipelineEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPipelinesResponse&gt; ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all OpenSearch Ingestion pipelines in the current Amazon Web Services account and Region. For more information, see Viewing Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ListPipelines(new ListPipelinesRequest());
    // TODO: Handle 'response' of type ListPipelinesResponse
}
catch (ApiException<ListPipelinesError> ex)
{
    if (ex.Error.TryGetOsisInvalidPaginationTokenException(out var error))
    {
        // TODO: Handle 'error' of type OsisInvalidPaginationTokenException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelinesRequest](src/AmazonOpensearch/Requests/Osis/ListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPipelinesResponse](src/AmazonOpensearch/Models/ListPipelinesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPipelinesError](src/AmazonOpensearch/Errors/ListPipelinesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OsisListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all resource tags associated with an OpenSearch Ingestion pipeline. For more information, see Tagging Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        Arn = "some example string",
    });
    // TODO: Handle 'response' of type OsisListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonOpensearch/Requests/Osis/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OsisListTagsForResourceResponse](src/AmazonOpensearch/Models/OsisListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonOpensearch/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutResourcePolicyResponse&gt; PutResourcePolicy(PutResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a resource-based policy to an OpenSearch Ingestion resource. Resource-based policies grant permissions to principals to perform actions on the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.PutResourcePolicy(new PutResourcePolicyRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type PutResourcePolicyResponse
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyRequest](src/AmazonOpensearch/Requests/Osis/PutResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutResourcePolicyResponse](src/AmazonOpensearch/Models/PutResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonOpensearch/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RevokePipelineEndpointConnectionsResponse&gt; RevokePipelineEndpointConnections(RevokePipelineEndpointConnectionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes pipeline endpoints from specified endpoint IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.RevokePipelineEndpointConnections(new RevokePipelineEndpointConnectionsRequest());
    // TODO: Handle 'response' of type RevokePipelineEndpointConnectionsResponse
}
catch (ApiException<RevokePipelineEndpointConnectionsError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokePipelineEndpointConnectionsRequest](src/AmazonOpensearch/Requests/Osis/RevokePipelineEndpointConnectionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RevokePipelineEndpointConnectionsResponse](src/AmazonOpensearch/Models/RevokePipelineEndpointConnectionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RevokePipelineEndpointConnectionsError](src/AmazonOpensearch/Errors/RevokePipelineEndpointConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartPipelineResponse&gt; StartPipeline(StartPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an OpenSearch Ingestion pipeline. For more information, see Starting an OpenSearch Ingestion pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.StartPipeline(new StartPipelineRequest { PipelineName = "some example string" });
    // TODO: Handle 'response' of type StartPipelineResponse
}
catch (ApiException<StartPipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPipelineRequest](src/AmazonOpensearch/Requests/Osis/StartPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartPipelineResponse](src/AmazonOpensearch/Models/StartPipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StartPipelineError](src/AmazonOpensearch/Errors/StartPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopPipelineResponse&gt; StopPipeline(StopPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an OpenSearch Ingestion pipeline. For more information, see Stopping an OpenSearch Ingestion pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.StopPipeline(new StopPipelineRequest { PipelineName = "some example string" });
    // TODO: Handle 'response' of type StopPipelineResponse
}
catch (ApiException<StopPipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopPipelineRequest](src/AmazonOpensearch/Requests/Osis/StopPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopPipelineResponse](src/AmazonOpensearch/Models/StopPipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[StopPipelineError](src/AmazonOpensearch/Errors/StopPipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags an OpenSearch Ingestion pipeline. For more information, see Tagging Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.TagResource2(new TagResource2Request { Arn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonOpensearch/Requests/Osis/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonOpensearch/Errors/TagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from an OpenSearch Ingestion pipeline. For more information, see Tagging Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.UntagResource2(new UntagResource2Request { Arn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonOpensearch/Requests/Osis/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonOpensearch/Errors/UntagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePipelineResponse&gt; UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an OpenSearch Ingestion pipeline. For more information, see Updating Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.UpdatePipeline(new UpdatePipelineRequest { PipelineName = "some example string" });
    // TODO: Handle 'response' of type UpdatePipelineResponse
}
catch (ApiException<UpdatePipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePipelineRequest](src/AmazonOpensearch/Requests/Osis/UpdatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePipelineResponse](src/AmazonOpensearch/Models/UpdatePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdatePipelineError](src/AmazonOpensearch/Errors/UpdatePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ValidatePipelineResponse&gt; ValidatePipeline(ValidatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks whether an OpenSearch Ingestion pipeline configuration is valid prior to creation. For more information, see Creating Amazon OpenSearch Ingestion pipelines.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Osis.ValidatePipeline(new ValidatePipelineRequest());
    // TODO: Handle 'response' of type ValidatePipelineResponse
}
catch (ApiException<ValidatePipelineError> ex)
{
    if (ex.Error.TryGetOsisValidationException(out var error))
    {
        // TODO: Handle 'error' of type OsisValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidatePipelineRequest](src/AmazonOpensearch/Requests/Osis/ValidatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidatePipelineResponse](src/AmazonOpensearch/Models/ValidatePipelineResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ValidatePipelineError](src/AmazonOpensearch/Errors/ValidatePipelineError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Packages

> Source: [Packages](src/AmazonOpensearch/Api/Packages.cs)

<details>
<summary><code>Task&lt;AssociatePackageResponse&gt; AssociatePackage(AssociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a package with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.AssociatePackage(new AssociatePackageRequest
    {
        PackageId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type AssociatePackageResponse
}
catch (ApiException<AssociatePackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociatePackageRequest](src/AmazonOpensearch/Requests/Packages/AssociatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociatePackageResponse](src/AmazonOpensearch/Models/AssociatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AssociatePackageError](src/AmazonOpensearch/Errors/AssociatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssociatePackageResponse&gt; AssociatePackageAmazonOpenSearchServicePackagesApi(AssociatePackageAmazonOpenSearchServicePackagesApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a package with an Amazon ES domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.AssociatePackageAmazonOpenSearchServicePackagesApi(
        new AssociatePackageAmazonOpenSearchServicePackagesApiRequest
        {
            PackageId = "some example string",
            DomainName = "some example string",
        });
    // TODO: Handle 'response' of type AssociatePackageResponse
}
catch (ApiException<AssociatePackageAmazonOpenSearchServicePackagesApiError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociatePackageAmazonOpenSearchServicePackagesApiRequest](src/AmazonOpensearch/Requests/Packages/AssociatePackageAmazonOpenSearchServicePackagesApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociatePackageResponse](src/AmazonOpensearch/Models/AssociatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AssociatePackageAmazonOpenSearchServicePackagesApiError](src/AmazonOpensearch/Errors/AssociatePackageAmazonOpenSearchServicePackagesApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AssociatePackagesResponse&gt; AssociatePackages(AssociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Operation in the Amazon OpenSearch Service API for associating multiple packages with a domain simultaneously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.AssociatePackages(new AssociatePackagesRequest());
    // TODO: Handle 'response' of type AssociatePackagesResponse
}
catch (ApiException<AssociatePackagesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociatePackagesRequest](src/AmazonOpensearch/Requests/Packages/AssociatePackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AssociatePackagesResponse](src/AmazonOpensearch/Models/AssociatePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AssociatePackagesError](src/AmazonOpensearch/Errors/AssociatePackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePackageResponse&gt; CreatePackage(CreatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.CreatePackage(new CreatePackageRequest());
    // TODO: Handle 'response' of type CreatePackageResponse
}
catch (ApiException<CreatePackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePackageRequest](src/AmazonOpensearch/Requests/Packages/CreatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePackageResponse](src/AmazonOpensearch/Models/CreatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreatePackageError](src/AmazonOpensearch/Errors/CreatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePackageResponse&gt; CreatePackage1(CreatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a package for use with Amazon ES domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.CreatePackage1(new CreatePackage1Request());
    // TODO: Handle 'response' of type CreatePackageResponse
}
catch (ApiException<CreatePackage1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePackage1Request](src/AmazonOpensearch/Requests/Packages/CreatePackage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePackageResponse](src/AmazonOpensearch/Models/CreatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreatePackage1Error](src/AmazonOpensearch/Errors/CreatePackage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePackageResponse&gt; DeletePackage(DeletePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Amazon OpenSearch Service package. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DeletePackage(new DeletePackageRequest { PackageId = "some example string" });
    // TODO: Handle 'response' of type DeletePackageResponse
}
catch (ApiException<DeletePackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePackageRequest](src/AmazonOpensearch/Requests/Packages/DeletePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePackageResponse](src/AmazonOpensearch/Models/DeletePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeletePackageError](src/AmazonOpensearch/Errors/DeletePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeletePackageResponse&gt; DeletePackage1(DeletePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the package.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DeletePackage1(new DeletePackage1Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type DeletePackageResponse
}
catch (ApiException<DeletePackage1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePackage1Request](src/AmazonOpensearch/Requests/Packages/DeletePackage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeletePackageResponse](src/AmazonOpensearch/Models/DeletePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeletePackage1Error](src/AmazonOpensearch/Errors/DeletePackage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribePackagesResponse&gt; DescribePackages(DescribePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes all packages available to OpenSearch Service. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DescribePackages(new DescribePackagesRequest());
    // TODO: Handle 'response' of type DescribePackagesResponse
}
catch (ApiException<DescribePackagesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePackagesRequest](src/AmazonOpensearch/Requests/Packages/DescribePackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribePackagesResponse](src/AmazonOpensearch/Models/DescribePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribePackagesError](src/AmazonOpensearch/Errors/DescribePackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsDescribePackagesResponse&gt; DescribePackages1(DescribePackages1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes all packages available to Amazon ES. Includes options for filtering, limiting the number of results, and pagination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DescribePackages1(new DescribePackages1Request());
    // TODO: Handle 'response' of type EsDescribePackagesResponse
}
catch (ApiException<DescribePackages1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePackages1Request](src/AmazonOpensearch/Requests/Packages/DescribePackages1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsDescribePackagesResponse](src/AmazonOpensearch/Models/EsDescribePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribePackages1Error](src/AmazonOpensearch/Errors/DescribePackages1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DissociatePackageResponse&gt; DissociatePackage(DissociatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a package from the specified Amazon OpenSearch Service domain. The package can't be in use with any OpenSearch index for the dissociation to succeed. The package is still available in OpenSearch Service for association later. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DissociatePackage(new DissociatePackageRequest
    {
        PackageId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DissociatePackageResponse
}
catch (ApiException<DissociatePackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DissociatePackageRequest](src/AmazonOpensearch/Requests/Packages/DissociatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DissociatePackageResponse](src/AmazonOpensearch/Models/DissociatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DissociatePackageError](src/AmazonOpensearch/Errors/DissociatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DissociatePackageResponse&gt; DissociatePackage1(DissociatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dissociates a package from the Amazon ES domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DissociatePackage1(new DissociatePackage1Request
    {
        PackageId = "some example string",
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DissociatePackageResponse
}
catch (ApiException<DissociatePackage1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DissociatePackage1Request](src/AmazonOpensearch/Requests/Packages/DissociatePackage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DissociatePackageResponse](src/AmazonOpensearch/Models/DissociatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DissociatePackage1Error](src/AmazonOpensearch/Errors/DissociatePackage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DissociatePackagesResponse&gt; DissociatePackages(DissociatePackagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dissociates multiple packages from a domain simultaneously.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.DissociatePackages(new DissociatePackagesRequest());
    // TODO: Handle 'response' of type DissociatePackagesResponse
}
catch (ApiException<DissociatePackagesError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DissociatePackagesRequest](src/AmazonOpensearch/Requests/Packages/DissociatePackagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DissociatePackagesResponse](src/AmazonOpensearch/Models/DissociatePackagesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DissociatePackagesError](src/AmazonOpensearch/Errors/DissociatePackagesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsGetPackageVersionHistoryResponse&gt; GetPackageVersionHistory12(GetPackageVersionHistory12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of versions of the package, along with their creation time and commit message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.GetPackageVersionHistory12(new GetPackageVersionHistory12Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type EsGetPackageVersionHistoryResponse
}
catch (ApiException<GetPackageVersionHistory12Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageVersionHistory12Request](src/AmazonOpensearch/Requests/Packages/GetPackageVersionHistory12Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsGetPackageVersionHistoryResponse](src/AmazonOpensearch/Models/EsGetPackageVersionHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPackageVersionHistory12Error](src/AmazonOpensearch/Errors/GetPackageVersionHistory12Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetPackageVersionHistoryResponse&gt; GetPackageVersionHistory2(GetPackageVersionHistory2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Amazon OpenSearch Service package versions, along with their creation time, commit message, and plugin properties (if the package is a zip plugin package). For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.GetPackageVersionHistory2(new GetPackageVersionHistory2Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type GetPackageVersionHistoryResponse
}
catch (ApiException<GetPackageVersionHistory2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPackageVersionHistory2Request](src/AmazonOpensearch/Requests/Packages/GetPackageVersionHistory2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetPackageVersionHistoryResponse](src/AmazonOpensearch/Models/GetPackageVersionHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetPackageVersionHistory2Error](src/AmazonOpensearch/Errors/GetPackageVersionHistory2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListDomainsForPackageResponse&gt; ListDomainsForPackage12(ListDomainsForPackage12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon ES domains associated with the package.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.ListDomainsForPackage12(new ListDomainsForPackage12Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type EsListDomainsForPackageResponse
}
catch (ApiException<ListDomainsForPackage12Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainsForPackage12Request](src/AmazonOpensearch/Requests/Packages/ListDomainsForPackage12Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListDomainsForPackageResponse](src/AmazonOpensearch/Models/EsListDomainsForPackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainsForPackage12Error](src/AmazonOpensearch/Errors/ListDomainsForPackage12Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDomainsForPackageResponse&gt; ListDomainsForPackage2(ListDomainsForPackage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all Amazon OpenSearch Service domains associated with a given package. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.ListDomainsForPackage2(new ListDomainsForPackage2Request
    {
        PackageId = "some example string",
    });
    // TODO: Handle 'response' of type ListDomainsForPackageResponse
}
catch (ApiException<ListDomainsForPackage2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainsForPackage2Request](src/AmazonOpensearch/Requests/Packages/ListDomainsForPackage2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDomainsForPackageResponse](src/AmazonOpensearch/Models/ListDomainsForPackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainsForPackage2Error](src/AmazonOpensearch/Errors/ListDomainsForPackage2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListPackagesForDomainResponse&gt; ListPackagesForDomain12(ListPackagesForDomain12Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all packages associated with the Amazon ES domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.ListPackagesForDomain12(new ListPackagesForDomain12Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type EsListPackagesForDomainResponse
}
catch (ApiException<ListPackagesForDomain12Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackagesForDomain12Request](src/AmazonOpensearch/Requests/Packages/ListPackagesForDomain12Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListPackagesForDomainResponse](src/AmazonOpensearch/Models/EsListPackagesForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPackagesForDomain12Error](src/AmazonOpensearch/Errors/ListPackagesForDomain12Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListPackagesForDomainResponse&gt; ListPackagesForDomain2(ListPackagesForDomain2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all packages associated with an Amazon OpenSearch Service domain. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.ListPackagesForDomain2(new ListPackagesForDomain2Request
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type ListPackagesForDomainResponse
}
catch (ApiException<ListPackagesForDomain2Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPackagesForDomain2Request](src/AmazonOpensearch/Requests/Packages/ListPackagesForDomain2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListPackagesForDomainResponse](src/AmazonOpensearch/Models/ListPackagesForDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListPackagesForDomain2Error](src/AmazonOpensearch/Errors/ListPackagesForDomain2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePackageResponse&gt; UpdatePackage(UpdatePackageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a package for use with Amazon OpenSearch Service domains. For more information, see Custom packages for Amazon OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.UpdatePackage(new UpdatePackageRequest());
    // TODO: Handle 'response' of type UpdatePackageResponse
}
catch (ApiException<UpdatePackageError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackageRequest](src/AmazonOpensearch/Requests/Packages/UpdatePackageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePackageResponse](src/AmazonOpensearch/Models/UpdatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdatePackageError](src/AmazonOpensearch/Errors/UpdatePackageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePackageResponse&gt; UpdatePackage1(UpdatePackage1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a package for use with Amazon ES domains.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.UpdatePackage1(new UpdatePackage1Request());
    // TODO: Handle 'response' of type UpdatePackageResponse
}
catch (ApiException<UpdatePackage1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackage1Request](src/AmazonOpensearch/Requests/Packages/UpdatePackage1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePackageResponse](src/AmazonOpensearch/Models/UpdatePackageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdatePackage1Error](src/AmazonOpensearch/Errors/UpdatePackage1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdatePackageScopeResponse&gt; UpdatePackageScope(UpdatePackageScopeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the scope of a package. Scope of the package defines users who can view and associate a package.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Packages.UpdatePackageScope(new UpdatePackageScopeRequest());
    // TODO: Handle 'response' of type UpdatePackageScopeResponse
}
catch (ApiException<UpdatePackageScopeError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePackageScopeRequest](src/AmazonOpensearch/Requests/Packages/UpdatePackageScopeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdatePackageScopeResponse](src/AmazonOpensearch/Models/UpdatePackageScopeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdatePackageScopeError](src/AmazonOpensearch/Errors/UpdatePackageScopeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Replication

> Source: [Replication](src/AmazonOpensearch/Api/Replication.cs)

<details>
<summary><code>Task&lt;AddReplicationPeerResponse&gt; AddReplicationPeer(AddReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts replicating a domain to a peer domain in another AWS Region. A domain can have one peer. The domain you call becomes the primary and the peer becomes the secondary, which receives a copy of the primary's indexes and serves read requests. Replication is established asynchronously. Use the DescribeDomainReplication operation to check whether the relationship has reached the ACTIVE state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.AddReplicationPeer(new AddReplicationPeerRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type AddReplicationPeerResponse
}
catch (ApiException<AddReplicationPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddReplicationPeerRequest](src/AmazonOpensearch/Requests/Replication/AddReplicationPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AddReplicationPeerResponse](src/AmazonOpensearch/Models/AddReplicationPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AddReplicationPeerError](src/AmazonOpensearch/Errors/AddReplicationPeerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDomainReplicationResponse&gt; DescribeDomainReplication(DescribeDomainReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the replication arrangement that a domain participates in, including the domain's role and the state of its relationship with each peer. A domain that is not replicating is returned with an empty Peers list and no Role. Returns ResourceNotFoundException if the domain does not exist.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.DescribeDomainReplication(new DescribeDomainReplicationRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDomainReplicationResponse
}
catch (ApiException<DescribeDomainReplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainReplicationRequest](src/AmazonOpensearch/Requests/Replication/DescribeDomainReplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDomainReplicationResponse](src/AmazonOpensearch/Models/DescribeDomainReplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainReplicationError](src/AmazonOpensearch/Errors/DescribeDomainReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FailoverReplicationResponse&gt; FailoverReplication(FailoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Promotes a secondary domain to primary without coordinating with the current primary. Use this operation when the primary is unreachable and you cannot wait for it to recover. Writes that had not yet replicated when the primary became unreachable are lost. You must set AllowDataLoss to acknowledge this. To promote a domain without losing writes, use the SwitchoverReplication operation instead. Call this operation in the Region of the domain you want to promote.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.FailoverReplication(new FailoverReplicationRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type FailoverReplicationResponse
}
catch (ApiException<FailoverReplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverReplicationRequest](src/AmazonOpensearch/Requests/Replication/FailoverReplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FailoverReplicationResponse](src/AmazonOpensearch/Models/FailoverReplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[FailoverReplicationError](src/AmazonOpensearch/Errors/FailoverReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemoveReplicationPeerResponse&gt; RemoveReplicationPeer(RemoveReplicationPeerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops replicating a domain to its peer. Replication ends for both domains, and each domain keeps the data it holds at that point. Neither domain is deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.RemoveReplicationPeer(new RemoveReplicationPeerRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type RemoveReplicationPeerResponse
}
catch (ApiException<RemoveReplicationPeerError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveReplicationPeerRequest](src/AmazonOpensearch/Requests/Replication/RemoveReplicationPeerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemoveReplicationPeerResponse](src/AmazonOpensearch/Models/RemoveReplicationPeerResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RemoveReplicationPeerError](src/AmazonOpensearch/Errors/RemoveReplicationPeerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SwitchoverReplicationResponse&gt; SwitchoverReplication(SwitchoverReplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Promotes a secondary domain to primary, coordinating with the current primary so that no writes are lost. Use this operation for planned role changes, such as testing your recovery procedure or moving write traffic to another Region. Call this operation in the Region of the domain you want to promote. If the current primary is unreachable, use the FailoverReplication operation instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Replication.SwitchoverReplication(new SwitchoverReplicationRequest
    {
        DomainName = "some example string",
    });
    // TODO: Handle 'response' of type SwitchoverReplicationResponse
}
catch (ApiException<SwitchoverReplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SwitchoverReplicationRequest](src/AmazonOpensearch/Requests/Replication/SwitchoverReplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SwitchoverReplicationResponse](src/AmazonOpensearch/Models/SwitchoverReplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[SwitchoverReplicationError](src/AmazonOpensearch/Errors/SwitchoverReplicationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityConfig

> Source: [SecurityConfig](src/AmazonOpensearch/Api/SecurityConfig.cs)

<details>
<summary><code>Task CreateSecurityConfig(CreateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specifies a security configuration for OpenSearch Serverless. For more information, see SAML authentication for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfig.CreateSecurityConfig(new CreateSecurityConfigOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceSecurityConfigApi.OpenSearchServerlessCreateSecurityConfig,
    });
}
catch (ApiException<CreateSecurityConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityConfigOperationRequest](src/AmazonOpensearch/Requests/SecurityConfig/CreateSecurityConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityConfigError](src/AmazonOpensearch/Errors/CreateSecurityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSecurityConfig(DeleteSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a security configuration for OpenSearch Serverless. For more information, see SAML authentication for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfig.DeleteSecurityConfig(new DeleteSecurityConfigOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSecurityConfig.OpenSearchServerlessDeleteSecurityConfig,
    });
}
catch (ApiException<DeleteSecurityConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityConfigOperationRequest](src/AmazonOpensearch/Requests/SecurityConfig/DeleteSecurityConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityConfigError](src/AmazonOpensearch/Errors/DeleteSecurityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSecurityConfig(GetSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an OpenSearch Serverless security configuration. For more information, see SAML authentication for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfig.GetSecurityConfig(new GetSecurityConfigOperationRequest
    {
        XAmzTarget = XAmzTargetGetSecurityConfig.OpenSearchServerlessGetSecurityConfig,
    });
}
catch (ApiException<GetSecurityConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSecurityConfigOperationRequest](src/AmazonOpensearch/Requests/SecurityConfig/GetSecurityConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetSecurityConfigError](src/AmazonOpensearch/Errors/GetSecurityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSecurityConfigs(ListSecurityConfigsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about configured OpenSearch Serverless security configurations. For more information, see SAML authentication for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfig.ListSecurityConfigs(new ListSecurityConfigsOperationRequest
    {
        XAmzTarget = XAmzTargetListSecurityConfigs.OpenSearchServerlessListSecurityConfigs,
    });
}
catch (ApiException<ListSecurityConfigsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityConfigsOperationRequest](src/AmazonOpensearch/Requests/SecurityConfig/ListSecurityConfigsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListSecurityConfigsError](src/AmazonOpensearch/Errors/ListSecurityConfigsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSecurityConfig(UpdateSecurityConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a security configuration for OpenSearch Serverless. For more information, see SAML authentication for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityConfig.UpdateSecurityConfig(new UpdateSecurityConfigOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateSecurityConfig.OpenSearchServerlessUpdateSecurityConfig,
    });
}
catch (ApiException<UpdateSecurityConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSecurityConfigOperationRequest](src/AmazonOpensearch/Requests/SecurityConfig/UpdateSecurityConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateSecurityConfigError](src/AmazonOpensearch/Errors/UpdateSecurityConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecurityPolicy

> Source: [SecurityPolicy](src/AmazonOpensearch/Api/SecurityPolicy.cs)

<details>
<summary><code>Task CreateSecurityPolicy(CreateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a security policy to be used by one or more OpenSearch Serverless collections. Security policies provide access to a collection and its OpenSearch Dashboards endpoint from public networks or specific VPC endpoints. They also allow you to secure a collection with a KMS encryption key. For more information, see Network access for Amazon OpenSearch Serverless and Encryption at rest for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityPolicy.CreateSecurityPolicy(new CreateSecurityPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceSecurityPolicyApi.OpenSearchServerlessCreateSecurityPolicy,
    });
}
catch (ApiException<CreateSecurityPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSecurityPolicyOperationRequest](src/AmazonOpensearch/Requests/SecurityPolicy/CreateSecurityPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[CreateSecurityPolicyError](src/AmazonOpensearch/Errors/CreateSecurityPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSecurityPolicy(DeleteSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OpenSearch Serverless security policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityPolicy.DeleteSecurityPolicy(new DeleteSecurityPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteSecurityPolicy.OpenSearchServerlessDeleteSecurityPolicy,
    });
}
catch (ApiException<DeleteSecurityPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSecurityPolicyOperationRequest](src/AmazonOpensearch/Requests/SecurityPolicy/DeleteSecurityPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[DeleteSecurityPolicyError](src/AmazonOpensearch/Errors/DeleteSecurityPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSecurityPolicy(GetSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a configured OpenSearch Serverless security policy. For more information, see Network access for Amazon OpenSearch Serverless and Encryption at rest for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityPolicy.GetSecurityPolicy(new GetSecurityPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetSecurityPolicy.OpenSearchServerlessGetSecurityPolicy,
    });
}
catch (ApiException<GetSecurityPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSecurityPolicyOperationRequest](src/AmazonOpensearch/Requests/SecurityPolicy/GetSecurityPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[GetSecurityPolicyError](src/AmazonOpensearch/Errors/GetSecurityPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSecurityPolicies(ListSecurityPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about configured OpenSearch Serverless security policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityPolicy.ListSecurityPolicies(new ListSecurityPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetListSecurityPolicies.OpenSearchServerlessListSecurityPolicies,
    });
}
catch (ApiException<ListSecurityPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSecurityPoliciesOperationRequest](src/AmazonOpensearch/Requests/SecurityPolicy/ListSecurityPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListSecurityPoliciesError](src/AmazonOpensearch/Errors/ListSecurityPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateSecurityPolicy(UpdateSecurityPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an OpenSearch Serverless security policy. For more information, see Network access for Amazon OpenSearch Serverless and Encryption at rest for Amazon OpenSearch Serverless.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SecurityPolicy.UpdateSecurityPolicy(new UpdateSecurityPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateSecurityPolicy.OpenSearchServerlessUpdateSecurityPolicy,
    });
}
catch (ApiException<UpdateSecurityPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSecurityPolicyOperationRequest](src/AmazonOpensearch/Requests/SecurityPolicy/UpdateSecurityPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[UpdateSecurityPolicyError](src/AmazonOpensearch/Errors/UpdateSecurityPolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonOpensearch/Api/Tags.cs)

<details>
<summary><code>Task&lt;string&gt; AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches tags to an existing Amazon OpenSearch Service domain, data source, or application. Tags are a set of case-sensitive key-value pairs. A domain, data source, or application can have up to 10 tags. For more information, see Tagging Amazon OpenSearch Service resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.AddTags(new AddTagsRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<AddTagsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsRequest](src/AmazonOpensearch/Requests/Tags/AddTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AddTagsError](src/AmazonOpensearch/Errors/AddTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; AddTags1(AddTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches tags to an existing Elasticsearch domain. Tags are a set of case-sensitive key value pairs. An Elasticsearch domain may have up to 10 tags. See Tagging Amazon Elasticsearch Service Domains for more information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.AddTags1(new AddTags1Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<AddTags1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTags1Request](src/AmazonOpensearch/Requests/Tags/AddTags1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[AddTags1Error](src/AmazonOpensearch/Errors/AddTags1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListTagsResponse&gt; ListTags(ListTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all resource tags for an Amazon OpenSearch Service domain, data source, or application. For more information, see Tagging Amazon OpenSearch Service resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTags(new ListTagsRequest { Arn = "some example string" });
    // TODO: Handle 'response' of type ListTagsResponse
}
catch (ApiException<ListTagsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsRequest](src/AmazonOpensearch/Requests/Tags/ListTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsResponse](src/AmazonOpensearch/Models/ListTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListTagsError](src/AmazonOpensearch/Errors/ListTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EsListTagsResponse&gt; ListTags1(ListTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all tags for the given Elasticsearch domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTags1(new ListTags1Request { Arn = "some example string" });
    // TODO: Handle 'response' of type EsListTagsResponse
}
catch (ApiException<ListTags1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTags1Request](src/AmazonOpensearch/Requests/Tags/ListTags1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EsListTagsResponse](src/AmazonOpensearch/Models/EsListTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListTags1Error](src/AmazonOpensearch/Errors/ListTags1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the tags for an OpenSearch Serverless resource. For more information, see Tagging Amazon OpenSearch Serverless collections.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResource2(new ListTagsForResource2Request
    {
        XAmzTarget = XAmzTargetAmazonOpenSearchServiceTagsApi.OpenSearchServerlessListTagsForResource,
    });
}
catch (ApiException<ListTagsForResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource2Request](src/AmazonOpensearch/Requests/Tags/ListTagsForResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource2Error](src/AmazonOpensearch/Errors/ListTagsForResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TagsRemoval

> Source: [TagsRemoval](src/AmazonOpensearch/Api/TagsRemoval.cs)

<details>
<summary><code>Task&lt;string&gt; RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified set of tags from an Amazon OpenSearch Service domain, data source, or application. For more information, see Tagging Amazon OpenSearch Service resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TagsRemoval.RemoveTags(new RemoveTagsRequest());
    // TODO: Handle 'response' of type string
}
catch (ApiException<RemoveTagsError> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsRequest](src/AmazonOpensearch/Requests/TagsRemoval/RemoveTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsError](src/AmazonOpensearch/Errors/RemoveTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; RemoveTags1(RemoveTags1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified set of tags from the specified Elasticsearch domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TagsRemoval.RemoveTags1(new RemoveTags1Request());
    // TODO: Handle 'response' of type string
}
catch (ApiException<RemoveTags1Error> ex)
{
    if (ex.Error.TryGetBaseException(out var error))
    {
        // TODO: Handle 'error' of type BaseException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTags1Request](src/AmazonOpensearch/Requests/TagsRemoval/RemoveTags1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonOpensearch/Core/Exceptions/ApiException.cs)&lt;[RemoveTags1Error](src/AmazonOpensearch/Errors/RemoveTags1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

