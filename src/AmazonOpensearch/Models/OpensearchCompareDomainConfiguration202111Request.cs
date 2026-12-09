using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;

namespace AmazonOpensearch.Models;

public record OpensearchCompareDomainConfiguration202111Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain to compare from.
    /// </summary>
    [JsonPropertyName("SourceDomainArn")]
    public required string SourceDomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the domain to compare against.
    /// </summary>
    [JsonPropertyName("TargetDomainArn")]
    public required string TargetDomainArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata categories to compare. At least one is required, and only the categories you name are read and returned. aliases alerting_monitors cluster_settings component_templates ingest_pipelines ism_policies — index state management policies security_action_groups security_internal_users security_role_mappings security_roles templates — index templates The set of categories grows over time, so this list is not fixed. A category the service does not recognise is rejected with the supported categories named in the error message.
    /// </summary>
    [JsonPropertyName("Categories")]
    public required IReadOnlyList<string> Categories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchCompareDomainConfiguration202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceDomainArn.ValueEquals(other.SourceDomainArn)
            && TargetDomainArn.ValueEquals(other.TargetDomainArn)
            && Categories.ValueEquals(other.Categories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceDomainArn);
        hash.AddValue(TargetDomainArn);
        hash.AddValue(Categories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
