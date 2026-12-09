using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record LifecyclePolicyDetail
{
    /// <summary>
    /// The type of lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The name of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The version of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyVersion")]
    public string? PolicyVersion { get; init; }

    /// <summary>
    /// The description of the lifecycle policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The JSON policy document without any whitespaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policy")]
    public IReadOnlyDictionary<string, JsonElement>? Policy
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The date the lifecycle policy was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public int? CreatedDate { get; init; }

    /// <summary>
    /// The timestamp of when the lifecycle policy was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public int? LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LifecyclePolicyDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && PolicyVersion.ValueEquals(other.PolicyVersion)
            && Description.ValueEquals(other.Description)
            && Policy.ValueEquals(other.Policy)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(PolicyVersion);
        hash.AddValue(Description);
        hash.AddValue(Policy);
        hash.AddValue(CreatedDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
