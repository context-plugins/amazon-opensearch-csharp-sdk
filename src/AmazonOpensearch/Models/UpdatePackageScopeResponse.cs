using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record UpdatePackageScopeResponse
{
    /// <summary>
    /// ID of the package whose scope was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageID")]
    public string? PackageId { get; init; }

    /// <summary>
    /// The operation that was performed on the package scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operation")]
    public Operation? Operation { get; init; }

    /// <summary>
    /// List of users who have access to the package after the scope update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PackageUserList")]
    public IReadOnlyList<string>? PackageUserList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatePackageScopeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackageId.ValueEquals(other.PackageId)
            && Operation.ValueEquals(other.Operation)
            && PackageUserList.ValueEquals(other.PackageUserList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackageId);
        hash.AddValue(Operation);
        hash.AddValue(PackageUserList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
