using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The license requirements for the package.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LicenseRequirement>))]
public sealed class LicenseRequirement : OpenStringEnum<LicenseRequirement>
{
    private LicenseRequirement(string value) : base(value)
    {
    }

    public static readonly LicenseRequirement Required = new("REQUIRED");

    public static readonly LicenseRequirement Optional = new("OPTIONAL");

    public static readonly LicenseRequirement None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onRequired,
        Func<TResult> onOptional,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Required => onRequired(),
            _ when this == Optional => onOptional(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequired, Action onOptional, Action onNone, Action<string> otherwise)
    {
        if (this == Required) onRequired();
        else if (this == Optional) onOptional();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
