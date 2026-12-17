using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Contract for the employee management business operations.
/// </summary>
public interface IEmployeeService
{
    /// <summary>
    /// Returns all registered employees.
    /// </summary>
    Task<ServiceResponse<List<Employee>>> GetEmployeesAsync();

    /// <summary>
    /// Returns an employee by its unique identifier.
    /// </summary>
    /// <param name="id">Unique employee identifier.</param>
    Task<ServiceResponse<Employee>> GetEmployeeByIdAsync(int id);

    /// <summary>
    /// Registers a new employee.
    /// </summary>
    /// <param name="newEmployee">Data of the employee to create.</param>
    Task<ServiceResponse<List<Employee>>> CreateEmployeeAsync(Employee newEmployee);

    /// <summary>
    /// Updates an existing employee.
    /// </summary>
    /// <param name="updatedEmployee">Updated employee data.</param>
    Task<ServiceResponse<List<Employee>>> UpdateEmployeeAsync(Employee updatedEmployee);

    /// <summary>
    /// Deactivates an employee by setting <c>IsActive</c> to <c>false</c>.
    /// </summary>
    /// <param name="id">Unique identifier of the employee to deactivate.</param>
    Task<ServiceResponse<List<Employee>>> DeactivateEmployeeAsync(int id);

    /// <summary>
    /// Deletes an employee by its unique identifier.
    /// </summary>
    /// <param name="id">Unique identifier of the employee to delete.</param>
    Task<ServiceResponse<List<Employee>>> DeleteEmployeeAsync(int id);
}
