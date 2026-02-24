# .NET Core 8.0 Employee API with Dapper

A complete backend API for the Employee Management System using .NET Core 8.0, Dapper ORM, and SQL Server.

## Project Structure

```
EmployeeAPI/
├── Controllers/
│   └── EmployeeController.cs       # API endpoints (CRUD)
├── Services/
│   ├── EmployeeService.cs         # Business logic with Dapper
│   └── IEmployeeService.cs        # Service interface
├── Models/
│   ├── Employee.cs                # Employee entity
│   └── ApiResponse.cs             # API response wrapper
├── Properties/
├── EmployeeAPI.csproj             # Project file
├── Program.cs                     # Application startup
├── appsettings.json               # Configuration
└── Database/
    └── CreateDatabase.sql         # SQL Server setup script
```

## Prerequisites

- .NET 8.0 SDK
- SQL Server (2016 or later)
- Visual Studio Code or Visual Studio 2022

## Installation & Setup

### 1. Create Database
Run the SQL script in SQL Server Management Studio:
```sql
-- Open and execute: EmployeeAPI/Database/CreateDatabase.sql
```

### 2. Configure Connection String
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=EmployeeDB;Trusted_Connection=true;Encrypt=false;"
  }
}
```

### 3. Restore Dependencies & Run
```bash
cd EmployeeAPI
dotnet restore
dotnet run
```

The API will start on: `https://localhost:5001`

## API Endpoints

### 1. GET All Employees
```
GET /api/employee
Response: 
{
  "success": true,
  "message": "Employees retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "John Doe",
      "department": "IT",
      "salary": 50000,
      "createdDate": "2025-02-21T10:30:00Z"
    }
  ]
}
```

### 2. GET Employee by ID
```
GET /api/employee/{id}
Example: GET /api/employee/1
```

### 3. CREATE New Employee
```
POST /api/employee
Body:
{
  "name": "Tom Wilson",
  "department": "Marketing",
  "salary": 48000
}
Response: 201 Created
```

### 4. UPDATE Employee
```
PUT /api/employee/{id}
Example: PUT /api/employee/1
Body:
{
  "name": "John Updated",
  "department": "IT",
  "salary": 55000
}
```

### 5. DELETE Employee
```
DELETE /api/employee/{id}
Example: DELETE /api/employee/1
```

### 6. Search Employees by Name
```
GET /api/employee/search/{searchTerm}
Example: GET /api/employee/search/john
```

### 7. Get Employees by Department
```
GET /api/employee/department/{department}
Example: GET /api/employee/department/IT
```

## Dapper Explanation

**Dapper** is a lightweight ORM (Object-Relational Mapping) that:
- Maps SQL query results directly to C# objects
- Provides extension methods on IDbConnection
- Is faster than Entity Framework
- Requires manual SQL queries

### Key Dapper Methods Used:

```csharp
// QueryAsync - Returns multiple records
var employees = await connection.QueryAsync<Employee>(query);

// QueryFirstOrDefaultAsync - Returns single record or null
var employee = await connection.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id });

// ExecuteAsync - Executes non-query command (INSERT, UPDATE, DELETE)
var rowsAffected = await connection.ExecuteAsync(query, parameters);

// QuerySingleAsync - Returns single record (throws if not found)
var id = await connection.QuerySingleAsync<int>(query, parameters);
```

## Example: How Dapper Works

```csharp
// SQL Query
const string query = "SELECT * FROM Employees WHERE Id = @Id";

// Open connection
using (IDbConnection connection = new SqlConnection(connectionString))
{
    // Dapper maps result to Employee object
    var employee = await connection.QueryFirstOrDefaultAsync<Employee>(
        query, 
        new { Id = 1 }  // Parameters
    );
}
// Result: Employee object populated from database
```

## Error Handling

All endpoints include:
- ✅ Input validation
- ✅ Null checks
- ✅ Exception handling
- ✅ Proper HTTP status codes
- ✅ Logging

## CORS Configuration

The API allows requests from React frontend (`http://localhost:3000`). 

To change, edit `Program.cs`:
```csharp
options.WithOrigins("http://your-frontend-url")
```

## Swagger Documentation

When running in Development:
- Swagger UI: `https://localhost:5001/swagger`
- OpenAPI JSON: `https://localhost:5001/swagger/v1/swagger.json`

## Connection to React Frontend

Update React API calls in `AddEmployee.js` and `EmployeeList.js`:

```javascript
const API_BASE_URL = 'https://localhost:5001/api/employee';

// Get all employees
fetch(`${API_BASE_URL}`)

// Add employee
fetch(`${API_BASE_URL}`, {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(newEmployee)
})

// Delete employee
fetch(`${API_BASE_URL}/${id}`, { method: 'DELETE' })
```

## Logging

Logs are configured in `appsettings.json`. View in console during development:
```
info: EmployeeAPI.Controllers.EmployeeController[0]
      Fetching all employees
```

## Performance Notes

- Uses connection pooling (managed by SqlClient)
- Includes indexes on frequently searched columns
- Async/await for non-blocking operations
- SCOPE_IDENTITY() for getting inserted record ID

## Next Steps

1. Add authentication (JWT tokens)
2. Add pagination for large datasets
3. Add caching (Redis)
4. Add unit tests
5. Add data validation attributes
