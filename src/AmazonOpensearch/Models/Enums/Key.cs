using System;
using System.Text.Json.Serialization;
using AmazonOpensearch.Core.Enum;

namespace AmazonOpensearch.Models.Enums;

/// <summary>
/// The configuration item to set, such as the admin role for the OpenSearch application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Key>))]
public sealed class Key : OpenStringEnum<Key>
{
    private Key(string value) : base(value)
    {
    }

    public static readonly Key OpensearchDashboardsDashboardAdminUsers = new(
        "opensearchDashboards.dashboardAdmin.users");

    public static readonly Key OpensearchDashboardsDashboardAdminGroups = new(
        "opensearchDashboards.dashboardAdmin.groups");

    public TResult Match<TResult>(Func<TResult> onOpensearchDashboardsDashboardAdminUsers,
        Func<TResult> onOpensearchDashboardsDashboardAdminGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OpensearchDashboardsDashboardAdminUsers => onOpensearchDashboardsDashboardAdminUsers(),
            _ when this == OpensearchDashboardsDashboardAdminGroups => onOpensearchDashboardsDashboardAdminGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpensearchDashboardsDashboardAdminUsers,
        Action onOpensearchDashboardsDashboardAdminGroups,
        Action<string> otherwise)
    {
        if (this == OpensearchDashboardsDashboardAdminUsers) onOpensearchDashboardsDashboardAdminUsers();
        else if (this == OpensearchDashboardsDashboardAdminGroups) onOpensearchDashboardsDashboardAdminGroups();
        else otherwise(Value);
    }
}
