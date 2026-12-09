using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record CollectionGroupDetail
{
    /// <summary>
    /// The unique identifier of the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Indicates whether standby replicas are used for the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standbyReplicas")]
    public string? StandbyReplicas { get; init; }

    /// <summary>
    /// The description of the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A map of key-value pairs associated with the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AossTag>? Tags { get; init; }

    /// <summary>
    /// The Epoch time when the collection group was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public int? CreatedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityLimits")]
    public CollectionGroupCapacityLimits? CapacityLimits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentCapacity")]
    public CurrentCapacity? CurrentCapacity { get; init; }

    /// <summary>
    /// The number of collections associated with the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfCollections")]
    public int? NumberOfCollections { get; init; }

    /// <summary>
    /// The generation of Amazon OpenSearch Serverless for the collection group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generation")]
    public string? Generation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollectionGroupDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && StandbyReplicas.ValueEquals(other.StandbyReplicas)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && CapacityLimits.ValueEquals(other.CapacityLimits)
            && CurrentCapacity.ValueEquals(other.CurrentCapacity)
            && NumberOfCollections.ValueEquals(other.NumberOfCollections)
            && Generation.ValueEquals(other.Generation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(StandbyReplicas);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(CreatedDate);
        hash.AddValue(CapacityLimits);
        hash.AddValue(CurrentCapacity);
        hash.AddValue(NumberOfCollections);
        hash.AddValue(Generation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
