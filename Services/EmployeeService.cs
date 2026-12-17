using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Api.DataContext;
using EmployeeManagement.Api.Models;

namespace EmployeeManagement.Api.Services;

/// <summary>
/// Business operations for employee management, backed by <see cref="ApplicationDbContext"/>.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private const string EmployeeNotFoundMessage = "Employee not found.";

    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes the service with the database context.
    /// </summary>
    /// <param name="context">The <see cref="ApplicationDbContext"/> instance.</param>
    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<List<Employee>>> GetEmployeesAsync()
    {
        var serviceResponse = new ServiceResponse<List<Employee>>();

        try
        {
            serviceResponse.Data = await _context.Employees.ToListAsync();
            if (serviceResponse.Data.Count == 0)
            {
                serviceResponse.Message = "No employees found.";
            }
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<Employee>> GetEmployeeByIdAsync(int id)
    {
        var serviceResponse = new ServiceResponse<Employee>();

        try
        {
            Employee? employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee is null)
            {
                serviceResponse.Message = EmployeeNotFoundMessage;
                serviceResponse.Success = false;
                return serviceResponse;
            }

            serviceResponse.Data = employee;
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<List<Employee>>> CreateEmployeeAsync(Employee newEmployee)
    {
        var serviceResponse = new ServiceResponse<List<Employee>>();

        try
        {
            if (newEmployee is null)
            {
                serviceResponse.Message = "Employee data is required.";
                serviceResponse.Success = false;
                return serviceResponse;
            }

            _context.Add(newEmployee);
            await _context.SaveChangesAsync();

            serviceResponse.Data = await _context.Employees.ToListAsync();
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<List<Employee>>> UpdateEmployeeAsync(Employee updatedEmployee)
    {
        var serviceResponse = new ServiceResponse<List<Employee>>();

        try
        {
            bool employeeExists = await _context.Employees.AnyAsync(e => e.Id == updatedEmployee.Id);

            if (!employeeExists)
            {
                serviceResponse.Message = EmployeeNotFoundMessage;
                serviceResponse.Success = false;
                return serviceResponse;
            }

            updatedEmployee.UpdatedAt = DateTime.Now;
            _context.Employees.Update(updatedEmployee);
            await _context.SaveChangesAsync();

            serviceResponse.Data = await _context.Employees.ToListAsync();
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<List<Employee>>> DeactivateEmployeeAsync(int id)
    {
        var serviceResponse = new ServiceResponse<List<Employee>>();

        try
        {
            Employee? employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee is null)
            {
                serviceResponse.Message = EmployeeNotFoundMessage;
                serviceResponse.Success = false;
                return serviceResponse;
            }

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            serviceResponse.Data = await _context.Employees.ToListAsync();
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }

    /// <inheritdoc/>
    public async Task<ServiceResponse<List<Employee>>> DeleteEmployeeAsync(int id)
    {
        var serviceResponse = new ServiceResponse<List<Employee>>();

        try
        {
            Employee? employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee is null)
            {
                serviceResponse.Message = EmployeeNotFoundMessage;
                serviceResponse.Success = false;
                return serviceResponse;
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            serviceResponse.Data = await _context.Employees.ToListAsync();
        }
        catch (Exception ex)
        {
            serviceResponse.Message = ex.Message;
            serviceResponse.Success = false;
        }
        return serviceResponse;
    }
}
