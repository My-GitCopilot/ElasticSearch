namespace ElasticSearch.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public bool Active { get; set; }

        public DateTime JoiningDate { get; set; }

        public Address Address { get; set; } = new();
    }
}
