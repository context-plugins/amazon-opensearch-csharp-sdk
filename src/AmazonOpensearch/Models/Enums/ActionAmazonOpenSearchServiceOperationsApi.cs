using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The name of the action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonOpenSearchServiceOperationsApi>))]
public sealed class ActionAmazonOpenSearchServiceOperationsApi : OpenStringEnum<ActionAmazonOpenSearchServiceOperationsApi>
{
    private ActionAmazonOpenSearchServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonOpenSearchServiceOperationsApi RebootNode = new("REBOOT_NODE");

    public static readonly ActionAmazonOpenSearchServiceOperationsApi RestartSearchProcess = new(
        "RESTART_SEARCH_PROCESS");

    public static readonly ActionAmazonOpenSearchServiceOperationsApi RestartDashboard = new("RESTART_DASHBOARD");

    public TResult Match<TResult>(Func<TResult> onRebootNode,
        Func<TResult> onRestartSearchProcess,
        Func<TResult> onRestartDashboard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RebootNode => onRebootNode(),
            _ when this == RestartSearchProcess => onRestartSearchProcess(),
            _ when this == RestartDashboard => onRestartDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onRebootNode,
        Action onRestartSearchProcess,
        Action onRestartDashboard,
        Action<string> otherwise)
    {
        if (this == RebootNode) onRebootNode();
        else if (this == RestartSearchProcess) onRestartSearchProcess();
        else if (this == RestartDashboard) onRestartDashboard();
        else otherwise(Value);
    }
}
