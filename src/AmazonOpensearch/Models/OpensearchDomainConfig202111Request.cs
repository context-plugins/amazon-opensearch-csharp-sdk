using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Extensions;
using AmazonOpensearch.Core.Models;
using AmazonOpensearch.Models.Enums;

namespace AmazonOpensearch.Models;

public record OpensearchDomainConfig202111Request
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterConfig")]
    public ClusterConfig? ClusterConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EBSOptions")]
    public EbsOptions? EbsOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotOptions")]
    public SnapshotOptions? SnapshotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPCOptions")]
    public VpcOptions? VpcOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CognitoOptions")]
    public CognitoOptions? CognitoOptions { get; init; }

    /// <summary>
    /// Key-value pairs to specify advanced configuration options. The following key-value pairs are supported: "rest.action.multi.allow_explicit_index": "true" | "false" - Note the use of a string rather than a boolean. Specifies whether explicit references to indexes are allowed inside the body of HTTP requests. If you want to configure access policies for domain sub-resources, such as specific indexes and domain APIs, you must disable this property. Default is true. "indices.fielddata.cache.size": "80" - Note the use of a string rather than a boolean. Specifies the percentage of heap space allocate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedOptions")]
    public IReadOnlyDictionary<string, string>? AdvancedOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Identity and Access Management (IAM) access policy as a JSON-formatted string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPolicies")]
    public string? AccessPolicies { get; init; }

    /// <summary>
    /// Specify either dual stack or IPv4 as your IP address type. Dual stack allows you to share domain resources across IPv4 and IPv6 address types, and is the recommended option. If your IP address type is currently set to dual stack, you can't change it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IPAddressType")]
    public IpAddressType? IpAddressType { get; init; }

    /// <summary>
    /// Options to publish OpenSearch logs to Amazon CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogPublishingOptions")]
    public IReadOnlyDictionary<string, LogPublishingOption>? LogPublishingOptions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionAtRestOptions")]
    public EncryptionAtRestOptions? EncryptionAtRestOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public DomainEndpointOptions? DomainEndpointOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeToNodeEncryptionOptions")]
    public NodeToNodeEncryptionOptions? NodeToNodeEncryptionOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedSecurityOptions")]
    public AdvancedSecurityOptionsInput? AdvancedSecurityOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityCenterOptions")]
    public IdentityCenterOptionsInput? IdentityCenterOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoTuneOptions")]
    public AutoTuneOptions? AutoTuneOptions { get; init; }

    /// <summary>
    /// This flag, when set to True, specifies whether the UpdateDomain request should return the results of a dry run analysis without actually applying the change. A dry run determines what type of deployment the update will cause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The type of dry run to perform. Basic only returns the type of deployment (blue/green or dynamic) that the update will cause. Verbose runs an additional check to validate the changes you're making. For more information, see Validating a domain update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRunMode")]
    public DryRunMode? DryRunMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffPeakWindowOptions")]
    public OffPeakWindowOptions? OffPeakWindowOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoftwareUpdateOptions")]
    public SoftwareUpdateOptions? SoftwareUpdateOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AIMLOptions")]
    public AimlOptionsInput? AimlOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentStrategyOptions")]
    public DeploymentStrategyOptions? DeploymentStrategyOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedSnapshotPauseOptions")]
    public AutomatedSnapshotPauseRequestOptions? AutomatedSnapshotPauseOptions { get; init; }

    /// <summary>
    /// The primary use case for the domain. For valid values, see DomainUseCase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCase")]
    public UseCase? UseCase { get; init; }

    /// <summary>
    /// The engine mode for the domain. The engine mode can't be changed after the domain is created. For valid values, see EngineMode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineMode")]
    public EngineMode? EngineMode { get; init; }

    /// <summary>
    /// A list of advisory warning codes to accept for this configuration change. By default, any advisory warning blocks the change. Include the code of each warning you want to accept so the change can proceed. You can find warning codes in the ValidationFailures list returned by DescribeDomainChangeProgress and DescribeDryRunProgress. Critical validation failures cannot be accepted and always block the change. If you omit this parameter or pass an empty list, all warnings block the change. For more information, see Validating a domain update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptedWarnings")]
    public IReadOnlyList<string>? AcceptedWarnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpensearchDomainConfig202111Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterConfig.ValueEquals(other.ClusterConfig)
            && EbsOptions.ValueEquals(other.EbsOptions)
            && SnapshotOptions.ValueEquals(other.SnapshotOptions)
            && VpcOptions.ValueEquals(other.VpcOptions)
            && CognitoOptions.ValueEquals(other.CognitoOptions)
            && AdvancedOptions.ValueEquals(other.AdvancedOptions)
            && AccessPolicies.ValueEquals(other.AccessPolicies)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && LogPublishingOptions.ValueEquals(other.LogPublishingOptions)
            && EncryptionAtRestOptions.ValueEquals(other.EncryptionAtRestOptions)
            && DomainEndpointOptions.ValueEquals(other.DomainEndpointOptions)
            && NodeToNodeEncryptionOptions.ValueEquals(other.NodeToNodeEncryptionOptions)
            && AdvancedSecurityOptions.ValueEquals(other.AdvancedSecurityOptions)
            && IdentityCenterOptions.ValueEquals(other.IdentityCenterOptions)
            && AutoTuneOptions.ValueEquals(other.AutoTuneOptions)
            && DryRun.ValueEquals(other.DryRun)
            && DryRunMode.ValueEquals(other.DryRunMode)
            && OffPeakWindowOptions.ValueEquals(other.OffPeakWindowOptions)
            && SoftwareUpdateOptions.ValueEquals(other.SoftwareUpdateOptions)
            && AimlOptions.ValueEquals(other.AimlOptions)
            && DeploymentStrategyOptions.ValueEquals(other.DeploymentStrategyOptions)
            && AutomatedSnapshotPauseOptions.ValueEquals(other.AutomatedSnapshotPauseOptions)
            && UseCase.ValueEquals(other.UseCase)
            && EngineMode.ValueEquals(other.EngineMode)
            && AcceptedWarnings.ValueEquals(other.AcceptedWarnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterConfig);
        hash.AddValue(EbsOptions);
        hash.AddValue(SnapshotOptions);
        hash.AddValue(VpcOptions);
        hash.AddValue(CognitoOptions);
        hash.AddValue(AdvancedOptions);
        hash.AddValue(AccessPolicies);
        hash.AddValue(IpAddressType);
        hash.AddValue(LogPublishingOptions);
        hash.AddValue(EncryptionAtRestOptions);
        hash.AddValue(DomainEndpointOptions);
        hash.AddValue(NodeToNodeEncryptionOptions);
        hash.AddValue(AdvancedSecurityOptions);
        hash.AddValue(IdentityCenterOptions);
        hash.AddValue(AutoTuneOptions);
        hash.AddValue(DryRun);
        hash.AddValue(DryRunMode);
        hash.AddValue(OffPeakWindowOptions);
        hash.AddValue(SoftwareUpdateOptions);
        hash.AddValue(AimlOptions);
        hash.AddValue(DeploymentStrategyOptions);
        hash.AddValue(AutomatedSnapshotPauseOptions);
        hash.AddValue(UseCase);
        hash.AddValue(EngineMode);
        hash.AddValue(AcceptedWarnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
