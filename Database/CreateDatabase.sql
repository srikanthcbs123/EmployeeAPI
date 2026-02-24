-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'EmployeeDB')
BEGIN
    CREATE DATABASE EmployeeDB;
END
GO

-- Use the database
USE EmployeeDB;
GO

-- Create Employees Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
BEGIN
    CREATE TABLE Employees
    (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Department NVARCHAR(100) NOT NULL,
        Salary DECIMAL(10, 2) NOT NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- Create index on Name for faster search
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Employees_Name')
BEGIN
    CREATE INDEX IX_Employees_Name ON Employees(Name);
END
GO

-- Create index on Department
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Employees_Department')
BEGIN
    CREATE INDEX IX_Employees_Department ON Employees(Department);
END
GO

-- Insert sample data (optional)
IF NOT EXISTS (SELECT * FROM Employees)
BEGIN
    INSERT INTO Employees (Name, Department, Salary, CreatedDate)
    VALUES 
        ('John Doe', 'IT', 50000, GETUTCDATE()),
        ('Jane Smith', 'HR', 45000, GETUTCDATE()),
        ('Mike Johnson', 'Sales', 55000, GETUTCDATE()),
        ('Sarah Williams', 'IT', 60000, GETUTCDATE()),
        ('Robert Brown', 'Finance', 52000, GETUTCDATE());
END
GO

-- Verify data
SELECT * FROM Employees;
GO

-- ========================================
-- STORED PROCEDURES FOR CRUD OPERATIONS
-- ========================================

-- 1. GET ALL EMPLOYEES
CREATE OR ALTER PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        Department,
        Salary,
        CreatedDate
    FROM Employees
    ORDER BY Id DESC;
END
GO

-- 2. GET EMPLOYEE BY ID
CREATE OR ALTER PROCEDURE sp_GetEmployeeById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        Department,
        Salary,
        CreatedDate
    FROM Employees
    WHERE Id = @Id;
END
GO

-- 3. CREATE NEW EMPLOYEE (INSERT)
CREATE OR ALTER PROCEDURE sp_AddEmployee
    @Name NVARCHAR(100),
    @Department NVARCHAR(100),
    @Salary DECIMAL(10, 2),
    @CreatedDate DATETIME,
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Insert new employee
    INSERT INTO Employees (Name, Department, Salary, CreatedDate)
    VALUES (@Name, @Department, @Salary, @CreatedDate);
    
    -- Return the new ID
    SET @NewId = SCOPE_IDENTITY();
END
GO

-- 4. UPDATE EMPLOYEE
CREATE OR ALTER PROCEDURE sp_UpdateEmployee
    @Id INT,
    @Name NVARCHAR(100),
    @Department NVARCHAR(100),
    @Salary DECIMAL(10, 2),
    @Result INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Employees
    SET 
        Name = @Name,
        Department = @Department,
        Salary = @Salary
    WHERE Id = @Id;
    
    -- Return rows affected via OUTPUT parameter
    SET @Result = @@ROWCOUNT;
END
GO

-- 5. DELETE EMPLOYEE
CREATE OR ALTER PROCEDURE sp_DeleteEmployee
    @Id INT,
    @Result INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Employees
    WHERE Id = @Id;
    
    -- Return rows affected via OUTPUT parameter
    SET @Result = @@ROWCOUNT;
END
GO

-- 6. SEARCH EMPLOYEES BY NAME
CREATE OR ALTER PROCEDURE sp_SearchEmployeesByName
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        Department,
        Salary,
        CreatedDate
    FROM Employees
    WHERE Name LIKE '%' + @SearchTerm + '%'
    ORDER BY Name;
END
GO

-- 7. GET EMPLOYEES BY DEPARTMENT
CREATE OR ALTER PROCEDURE sp_GetEmployeesByDepartment
    @Department NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Id,
        Name,
        Department,
        Salary,
        CreatedDate
    FROM Employees
    WHERE Department = @Department
    ORDER BY Name;
END
GO

-- 8. GET EMPLOYEE COUNT
CREATE OR ALTER PROCEDURE sp_GetEmployeeCount
    @Count INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT @Count = COUNT(*) FROM Employees;
END
GO

-- 9. GET SALARY STATISTICS
CREATE OR ALTER PROCEDURE sp_GetSalaryStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Department,
        COUNT(*) AS EmployeeCount,
        AVG(Salary) AS AverageSalary,
        MIN(Salary) AS MinSalary,
        MAX(Salary) AS MaxSalary,
        SUM(Salary) AS TotalSalary
    FROM Employees
    GROUP BY Department
    ORDER BY Department;
END
GO

-- 10. DELETE ALL EMPLOYEES (FOR TESTING)
CREATE OR ALTER PROCEDURE sp_DeleteAllEmployees
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Employees;
END
GO

-- Test stored procedures (optional)
PRINT 'All Stored Procedures Created Successfully!';
GO
