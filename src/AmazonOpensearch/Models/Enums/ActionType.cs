using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The type of Auto-Tune action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionType>))]
public sealed class ActionType : OpenStringEnum<ActionType>
{
    private ActionType(string value) : base(value)
    {
    }

    public static readonly ActionType JvmHeapSizeTuning = new("JVM_HEAP_SIZE_TUNING");

    public static readonly ActionType JvmYoungGenTuning = new("JVM_YOUNG_GEN_TUNING");

    public TResult Match<TResult>(Func<TResult> onJvmHeapSizeTuning,
        Func<TResult> onJvmYoungGenTuning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == JvmHeapSizeTuning => onJvmHeapSizeTuning(),
            _ when this == JvmYoungGenTuning => onJvmYoungGenTuning(),
            _ => otherwise(Value)
        };

    public void Match(Action onJvmHeapSizeTuning, Action onJvmYoungGenTuning, Action<string> otherwise)
    {
        if (this == JvmHeapSizeTuning) onJvmHeapSizeTuning();
        else if (this == JvmYoungGenTuning) onJvmYoungGenTuning();
        else otherwise(Value);
    }
}
