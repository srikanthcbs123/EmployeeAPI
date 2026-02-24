namespace EmployeeAPI.Models
{
    /// <summary>
    /// Employee Model - Represents an employee record
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
