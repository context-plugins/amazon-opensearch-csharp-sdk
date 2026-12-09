using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CreateCollectionRequest
{
    /// <summary>
    /// Name of the collection.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// Description of the collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// An arbitrary set of tags (key–value pairs) to associate with the OpenSearch Serverless collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AossTag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether standby replicas should be used for a collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standbyReplicas")]
    public string? StandbyReplicas { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vectorOptions")]
    public VectorOptions? VectorOptions { get; init; }

    /// <summary>
    /// The name of the collection group to associate with the collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("collectionGroupName")]
    public string? CollectionGroupName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionConfig")]
    public EncryptionConfig? EncryptionConfig { get; init; }

    /// <summary>
    /// Indicates whether to enable deletion protection for the collection. When set to ENABLED, the collection cannot be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtection")]
    public string? DeletionProtection { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCollectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && StandbyReplicas.ValueEquals(other.StandbyReplicas)
            && VectorOptions.ValueEquals(other.VectorOptions)
            && CollectionGroupName.ValueEquals(other.CollectionGroupName)
            && EncryptionConfig.ValueEquals(other.EncryptionConfig)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(StandbyReplicas);
        hash.AddValue(VectorOptions);
        hash.AddValue(CollectionGroupName);
        hash.AddValue(EncryptionConfig);
        hash.AddValue(DeletionProtection);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
