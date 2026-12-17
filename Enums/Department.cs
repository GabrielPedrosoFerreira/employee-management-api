using System.ComponentModel;
using System.Text.Json.Serialization;

namespace EmployeeManagement.Api.Enums;

/// <summary>
/// Departments available in the organization.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Department
{
    /// <summary>
    /// Human Resources, responsible for people management.
    /// </summary>
    [Description("Human Resources")]
    HumanResources = 1,

    /// <summary>
    /// Finance, responsible for financial management.
    /// </summary>
    [Description("Finance")]
    Finance = 2,

    /// <summary>
    /// Purchasing, responsible for procurement.
    /// </summary>
    [Description("Purchasing")]
    Purchasing = 3,

    /// <summary>
    /// Customer Service, responsible for customer relationships.
    /// </summary>
    [Description("Customer Service")]
    CustomerService = 4,

    /// <summary>
    /// Facilities, responsible for cleaning and maintenance.
    /// </summary>
    [Description("Facilities")]
    Facilities = 5,
}
