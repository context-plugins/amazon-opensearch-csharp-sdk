using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The current status of the pipeline.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreatingUpdating>))]
public sealed class StatusCreatingUpdating : OpenStringEnum<StatusCreatingUpdating>
{
    private StatusCreatingUpdating(string value) : base(value)
    {
    }

    public static readonly StatusCreatingUpdating Creating = new("CREATING");

    public static readonly StatusCreatingUpdating Active = new("ACTIVE");

    public static readonly StatusCreatingUpdating Updating = new("UPDATING");

    public static readonly StatusCreatingUpdating Deleting = new("DELETING");

    public static readonly StatusCreatingUpdating CreateFailed = new("CREATE_FAILED");

    public static readonly StatusCreatingUpdating UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusCreatingUpdating Starting = new("STARTING");

    public static readonly StatusCreatingUpdating StartFailed = new("START_FAILED");

    public static readonly StatusCreatingUpdating Stopping = new("STOPPING");

    public static readonly StatusCreatingUpdating Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onStarting,
        Func<TResult> onStartFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == Starting => onStarting(),
            _ when this == StartFailed => onStartFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onStarting,
        Action onStartFailed,
        Action onStopping,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == Starting) onStarting();
        else if (this == StartFailed) onStartFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
