using HRManagement.Domain.Common;
using HRManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Domain.Entities
{
    public class Contract:BaseEntity
    {
        public int EmployeeId { get; set; }
        public ContractType ContractType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Salary { get; set; }
        public string Terms { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        // Navigation Properties
        public Employee Employee { get; set; } = null!;
    }
}
