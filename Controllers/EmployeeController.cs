using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;
using EmployeeAPI.Services;
using Dapper;

namespace EmployeeAPI.Controllers
{
    /// <summary>
    /// Employee API Controller - CRUD operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeeController> _logger;
        private readonly IConfiguration _configuration;

        public EmployeeController(IEmployeeService employeeService, ILogger<EmployeeController> logger, IConfiguration configuration)
        {
            _employeeService = employeeService;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// GET: api/employee
        /// Get all employees
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<Employee>>>> GetAllEmployees()
        {
            try
            {
                _logger.LogInformation("Fetching all employees");
                var employees = await _employeeService.GetAllEmployeesAsync();
                
                return Ok(new ApiResponse<IEnumerable<Employee>>
                {
                    Success = true,
                    Message = "Employees retrieved successfully",
                    Data = employees
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employees: {ex.Message}");
                return StatusCode(500, new ApiResponse<IEnumerable<Employee>>
                {
                    Success = false,
                    Message = "An error occurred while fetching employees"
                });
            }
        }

        /// <summary>
        /// GET: api/employee/{id}
        /// Get employee by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Employee>>> GetEmployeeById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<Employee>
                    {
                        Success = false,
                        Message = "Invalid employee ID"
                    });

                _logger.LogInformation($"Fetching employee with ID: {id}");
                var employee = await _employeeService.GetEmployeeByIdAsync(id);

                if (employee == null)
                    return NotFound(new ApiResponse<Employee>
                    {
                        Success = false,
                        Message = $"Employee with ID {id} not found"
                    });

                return Ok(new ApiResponse<Employee>
                {
                    Success = true,
                    Message = "Employee retrieved successfully",
                    Data = employee
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employee: {ex.Message}");
                return StatusCode(500, new ApiResponse<Employee>
                {
                    Success = false,
                    Message = "An error occurred while fetching the employee"
                });
            }
        }

        /// <summary>
        /// POST: api/employee
        /// Add new employee
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<Employee>>> AddEmployee(Employee employee)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(employee.Name))
                    return BadRequest(new ApiResponse<Employee>
                    {
                        Success = false,
                        Message = "Employee name is required"
                    });

                if (string.IsNullOrWhiteSpace(employee.Department))
                    return BadRequest(new ApiResponse<Employee>
                    {
                        Success = false,
                        Message = "Department is required"
                    });

                if (employee.Salary < 0)
                    return BadRequest(new ApiResponse<Employee>
                    {
                        Success = false,
                        Message = "Salary cannot be negative"
                    });

                _logger.LogInformation($"Adding new employee: {employee.Name}");
                var newId = await _employeeService.AddEmployeeAsync(employee);
                employee.Id = newId;

                return CreatedAtAction(nameof(GetEmployeeById), new { id = newId }, 
                    new ApiResponse<Employee>
                    {
                        Success = true,
                        Message = "Employee added successfully",
                        Data = employee
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding employee: {ex.Message}");
                return StatusCode(500, new ApiResponse<Employee>
                {
                    Success = false,
                    Message = "An error occurred while adding the employee"
                });
            }
        }

        /// <summary>
        /// PUT: api/employee/{id}
        /// Update existing employee
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<string>>> UpdateEmployee(int id, Employee employee)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid employee ID"
                    });

                if (string.IsNullOrWhiteSpace(employee.Name))
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Employee name is required"
                    });

                if (employee.Salary < 0)
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Salary cannot be negative"
                    });

                // Check if employee exists
                var existingEmployee = await _employeeService.GetEmployeeByIdAsync(id);
                if (existingEmployee == null)
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Employee with ID {id} not found"
                    });

                employee.Id = id;
                _logger.LogInformation($"Updating employee with ID: {id}");
                var result = await _employeeService.UpdateEmployeeAsync(employee);

                if (!result)
                    return StatusCode(500, new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Failed to update employee"
                    });

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Employee updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating employee: {ex.Message}");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while updating the employee"
                });
            }
        }

        /// <summary>
        /// DELETE: api/employee/{id}
        /// Delete employee
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<string>>> DeleteEmployee(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid employee ID"
                    });

                // Check if employee exists
                var employee = await _employeeService.GetEmployeeByIdAsync(id);
                if (employee == null)
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = $"Employee with ID {id} not found"
                    });

                _logger.LogInformation($"Deleting employee with ID: {id}");
                var result = await _employeeService.DeleteEmployeeAsync(id);

                if (!result)
                    return StatusCode(500, new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Failed to delete employee"
                    });

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Employee deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting employee: {ex.Message}");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred while deleting the employee"
                });
            }
        }

        /// <summary>
        /// GET: api/employee/search/{searchTerm}
        /// Search employees by name
        /// </summary>
        [HttpGet("search/{searchTerm}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<Employee>>>> SearchEmployees(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return BadRequest(new ApiResponse<IEnumerable<Employee>>
                    {
                        Success = false,
                        Message = "Search term is required"
                    });

                _logger.LogInformation($"Searching employees with term: {searchTerm}");
                var employees = await _employeeService.SearchEmployeesByNameAsync(searchTerm);

                return Ok(new ApiResponse<IEnumerable<Employee>>
                {
                    Success = true,
                    Message = $"Found {employees.Count()} employee(s)",
                    Data = employees
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching employees: {ex.Message}");
                return StatusCode(500, new ApiResponse<IEnumerable<Employee>>
                {
                    Success = false,
                    Message = "An error occurred while searching"
                });
            }
        }

        /// <summary>
        /// GET: api/employee/department/{department}
        /// Get employees by department
        /// </summary>
        [HttpGet("department/{department}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<Employee>>>> GetByDepartment(string department)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(department))
                    return BadRequest(new ApiResponse<IEnumerable<Employee>>
                    {
                        Success = false,
                        Message = "Department is required"
                    });

                _logger.LogInformation($"Fetching employees from department: {department}");
                var employees = await _employeeService.GetEmployeesByDepartmentAsync(department);

                return Ok(new ApiResponse<IEnumerable<Employee>>
                {
                    Success = true,
                    Message = $"Found {employees.Count()} employee(s) in {department}",
                    Data = employees
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching employees by department: {ex.Message}");
                return StatusCode(500, new ApiResponse<IEnumerable<Employee>>
                {
                    Success = false,
                    Message = "An error occurred while fetching employees"
                });
            }
        }

        /// <summary>
        /// GET: api/employee/statistics
        /// Get salary statistics by department
        /// Calls: sp_GetSalaryStatistics
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<object>>> GetSalaryStatistics()
        {
            try
            {
                _logger.LogInformation("Fetching salary statistics");

                using (System.Data.IDbConnection connection = new System.Data.SqlClient.SqlConnection(
                    _configuration.GetConnectionString("DefaultConnection")))
                {
                    var statistics = await connection.QueryAsync<dynamic>(
                        "sp_GetSalaryStatistics",
                        commandType: System.Data.CommandType.StoredProcedure
                    );
 
                   
                    return Ok(new ApiResponse<object>
                    {
                        Success = true,
                        Message = "Salary statistics retrieved successfully",
                        Data = statistics
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching statistics: {ex.Message}");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while fetching statistics"
                });
            }
        }
    }
}
