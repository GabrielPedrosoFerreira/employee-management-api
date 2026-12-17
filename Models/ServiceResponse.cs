namespace EmployeeManagement.Api.Models;

/// <summary>
/// Generic wrapper that standardizes API service responses.
/// </summary>
/// <typeparam name="T">Type of the data carried by the response.</typeparam>
public class ServiceResponse<T>
{
    /// <summary>
    /// Data returned by the operation.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Descriptive message about the operation, useful as client feedback.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Whether the operation succeeded.
    /// </summary>
    public bool Success { get; set; } = true;
}
