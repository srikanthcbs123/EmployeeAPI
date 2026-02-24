using EmployeeAPI.Models;

namespace EmployeeAPI.Services
{
    /// <summary>
    /// Employee Service Interface
    /// </summary>
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee?> GetEmployeeByIdAsync(int id);
        Task<int> AddEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);
        Task<IEnumerable<Employee>> SearchEmployeesByNameAsync(string searchTerm);
        Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string department);
    }
}
