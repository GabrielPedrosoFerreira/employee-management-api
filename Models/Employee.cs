using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Enums;

namespace EmployeeManagement.Api.Models;

/// <summary>
/// Employee entity, also used as the API data transfer object (DTO).
/// </summary>
public class Employee
{
    /// <summary>
    /// Unique employee identifier.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Employee first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Employee last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Department the employee belongs to.
    /// </summary>
    public Department Department { get; set; }

    /// <summary>
    /// Whether the employee is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Employee work shift.
    /// </summary>
    public WorkShift Shift { get; set; }

    /// <summary>
    /// Date and time the employee record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Date and time the employee record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
