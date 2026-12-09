using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of action that will be taken on the domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeScheduledAction>))]
public sealed class TypeScheduledAction : OpenStringEnum<TypeScheduledAction>
{
    private TypeScheduledAction(string value) : base(value)
    {
    }

    public static readonly TypeScheduledAction ServiceSoftwareUpdate = new("SERVICE_SOFTWARE_UPDATE");

    public static readonly TypeScheduledAction JvmHeapSizeTuning = new("JVM_HEAP_SIZE_TUNING");

    public static readonly TypeScheduledAction JvmYoungGenTuning = new("JVM_YOUNG_GEN_TUNING");

    public TResult Match<TResult>(Func<TResult> onServiceSoftwareUpdate,
        Func<TResult> onJvmHeapSizeTuning,
        Func<TResult> onJvmYoungGenTuning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceSoftwareUpdate => onServiceSoftwareUpdate(),
            _ when this == JvmHeapSizeTuning => onJvmHeapSizeTuning(),
            _ when this == JvmYoungGenTuning => onJvmYoungGenTuning(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceSoftwareUpdate,
        Action onJvmHeapSizeTuning,
        Action onJvmYoungGenTuning,
        Action<string> otherwise)
    {
        if (this == ServiceSoftwareUpdate) onServiceSoftwareUpdate();
        else if (this == JvmHeapSizeTuning) onJvmHeapSizeTuning();
        else if (this == JvmYoungGenTuning) onJvmYoungGenTuning();
        else otherwise(Value);
    }
}
