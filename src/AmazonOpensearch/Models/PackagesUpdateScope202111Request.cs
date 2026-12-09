using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record PackagesUpdateScope202111Request
{
    /// <summary>
    /// ID of the package whose scope is being updated.
    /// </summary>
    [JsonPropertyName("PackageID")]
    public required string PackageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operation to perform on the package scope (e.g., add/remove/override users).
    /// </summary>
    [JsonPropertyName("Operation")]
    public required OperationPackagesUpdateScope202111Request Operation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of users to be added or removed from the package scope.
    /// </summary>
    [JsonPropertyName("PackageUserList")]
    public required IReadOnlyList<string> PackageUserList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PackagesUpdateScope202111Request? other)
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
