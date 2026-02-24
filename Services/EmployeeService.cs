using Dapper;
using System.Data;
using System.Data.SqlClient;
using EmployeeAPI.Models;

namespace EmployeeAPI.Services
{
    /// <summary>
    /// Employee Service - Handles all database operations using Dapper with Stored Procedures
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly string _connectionString;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(IConfiguration configuration, ILogger<EmployeeService> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string not found");
            _logger = logger;
        }

        /// <summary>
        /// Get all employees from database using stored procedure
        /// Stored Procedure: sp_GetAllEmployees
        /// </summary>
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation("Executing stored procedure: sp_GetAllEmployees");
                    
                    var employees = await connection.QueryAsync<Employee>(
                        "sp_GetAllEmployees",
                        commandType: CommandType.StoredProcedure
                    );
                    
                    _logger.LogInformation($"Retrieved {employees.Count()} employees");
                    return employees;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetAllEmployeesAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get employee by ID using stored procedure
        /// Stored Procedure: sp_GetEmployeeById
        /// </summary>
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_GetEmployeeById with Id = {id}");
                    
                    var employee = await connection.QueryFirstOrDefaultAsync<Employee>(
                        "sp_GetEmployeeById",
                        new { Id = id },
                        commandType: CommandType.StoredProcedure
                    );
                    
                    if (employee != null)
                        _logger.LogInformation($"Employee found: {employee.Name}");
                    else
                        _logger.LogInformation($"Employee with Id {id} not found");
                    
                    return employee;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetEmployeeByIdAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Add new employee to database using stored procedure
        /// Stored Procedure: sp_AddEmployee
        /// </summary>
        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_AddEmployee - Adding {employee.Name}");
                    
                    var parameters = new DynamicParameters();
                    parameters.Add("@Name", employee.Name);
                    parameters.Add("@Department", employee.Department);
                    parameters.Add("@Salary", employee.Salary);
                    parameters.Add("@CreatedDate", employee.CreatedDate);
                    parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    
                    await connection.ExecuteAsync(
                        "sp_AddEmployee",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    
                    int newId = parameters.Get<int>("@NewId");
                    _logger.LogInformation($"Employee added successfully with Id: {newId}");
                    
                    return newId;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in AddEmployeeAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Update existing employee using stored procedure
        /// Stored Procedure: sp_UpdateEmployee
        /// </summary>
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_UpdateEmployee - Updating Id = {employee.Id}");
                    
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", employee.Id);
                    parameters.Add("@Name", employee.Name);
                    parameters.Add("@Department", employee.Department);
                    parameters.Add("@Salary", employee.Salary);
                    parameters.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    
                    await connection.ExecuteAsync(
                        "sp_UpdateEmployee",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    
                    int result = parameters.Get<int>("@Result");
                    bool success = result > 0;
                    _logger.LogInformation($"Update result: {(success ? "Success - " + result + " records updated" : "No records updated")}");
                    
                    return success;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateEmployeeAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Delete employee by ID using stored procedure
        /// Stored Procedure: sp_DeleteEmployee
        /// </summary>
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_DeleteEmployee - Deleting Id = {id}");
                    
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", id);
                    parameters.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    
                    await connection.ExecuteAsync(
                        "sp_DeleteEmployee",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                    
                    int result = parameters.Get<int>("@Result");
                    bool success = result > 0;
                    _logger.LogInformation($"Delete result: {(success ? "Success - " + result + " records deleted" : "No records deleted")}");
                    
                    return success;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in DeleteEmployeeAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Search employees by name using stored procedure
        /// Stored Procedure: sp_SearchEmployeesByName
        /// </summary>
        public async Task<IEnumerable<Employee>> SearchEmployeesByNameAsync(string searchTerm)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_SearchEmployeesByName - Search term: {searchTerm}");
                    
                    var employees = await connection.QueryAsync<Employee>(
                        "sp_SearchEmployeesByName",
                        new { SearchTerm = searchTerm },
                        commandType: CommandType.StoredProcedure
                    );
                    
                    _logger.LogInformation($"Search returned {employees.Count()} results");
                    return employees;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in SearchEmployeesByNameAsync: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get employees by department using stored procedure
        /// Stored Procedure: sp_GetEmployeesByDepartment
        /// </summary>
        public async Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string department)
        {
            try
            {
                using (IDbConnection connection = new SqlConnection(_connectionString))
                {
                    _logger.LogInformation($"Executing stored procedure: sp_GetEmployeesByDepartment - Department: {department}");
                    
                    var employees = await connection.QueryAsync<Employee>(
                        "sp_GetEmployeesByDepartment",
                        new { Department = department },
                        commandType: CommandType.StoredProcedure
                    );
                    
                    _logger.LogInformation($"Retrieved {employees.Count()} employees from {department}");
                    return employees;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetEmployeesByDepartmentAsync: {ex.Message}");
                throw;
            }
        }
    }
}
