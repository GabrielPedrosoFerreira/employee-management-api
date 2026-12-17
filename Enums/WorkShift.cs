using System.ComponentModel;
using System.Text.Json.Serialization;

namespace EmployeeManagement.Api.Enums;

/// <summary>
/// Available work shifts.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WorkShift
{
    /// <summary>
    /// Morning shift, 6 AM to 2 PM.
    /// </summary>
    [Description("Morning")]
    Morning = 1,

    /// <summary>
    /// Afternoon shift, 2 PM to 10 PM.
    /// </summary>
    [Description("Afternoon")]
    Afternoon = 2,

    /// <summary>
    /// Night shift, 10 PM to 6 AM.
    /// </summary>
    [Description("Night")]
    Night = 3
}
