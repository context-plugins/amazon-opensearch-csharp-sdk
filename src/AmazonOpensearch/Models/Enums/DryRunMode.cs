using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of dry run to perform. Basic only returns the type of deployment (blue/green or dynamic) that the update will cause. Verbose runs an additional check to validate the changes you're making. For more information, see Validating a domain update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DryRunMode>))]
public sealed class DryRunMode : OpenStringEnum<DryRunMode>
{
    private DryRunMode(string value) : base(value)
    {
    }

    public static readonly DryRunMode Basic = new("Basic");

    public static readonly DryRunMode Verbose = new("Verbose");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onVerbose, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Verbose => onVerbose(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onVerbose, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Verbose) onVerbose();
        else otherwise(Value);
    }
}
