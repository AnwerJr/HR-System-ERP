using HRManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Domain.Entities
{
    public class Employee:BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public DateTime HireDate { get; set; }
        public string Position { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public int DepartmentId { get; set; }

        // Navigation Properties
        public Department Department { get; set; } = null!;
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
