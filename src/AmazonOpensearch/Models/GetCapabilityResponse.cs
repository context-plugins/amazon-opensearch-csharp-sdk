using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record GetCapabilityResponse
{
    /// <summary>
    /// The name of the capability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilityName")]
    public string? CapabilityName { get; init; }

    /// <summary>
    /// The unique identifier of the OpenSearch UI application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationId")]
    public string? ApplicationId { get; init; }

    /// <summary>
    /// The current status of the capability. Possible values: creating, create_failed, active, updating, update_failed, deleting, delete_failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusVariantTdukch? Status { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilityConfig")]
    public CapabilityExtendedResponseConfig? CapabilityConfig { get; init; }

    /// <summary>
    /// A list of failures associated with the capability, if any. Each failure includes a reason and details about what went wrong.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failures")]
    public IReadOnlyList<CapabilityFailure>? Failures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCapabilityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapabilityName.ValueEquals(other.CapabilityName)
            && ApplicationId.ValueEquals(other.ApplicationId)
            && Status.ValueEquals(other.Status)
            && CapabilityConfig.ValueEquals(other.CapabilityConfig)
            && Failures.ValueEquals(other.Failures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapabilityName);
        hash.AddValue(ApplicationId);
        hash.AddValue(Status);
        hash.AddValue(CapabilityConfig);
        hash.AddValue(Failures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
