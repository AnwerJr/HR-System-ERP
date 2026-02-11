using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Domain.Entities;

namespace HRManagement.Application.Contracts.Persistence
{
    public interface ISalaryRepository : IGenericRepository<Salary>
    {
        Task<IReadOnlyList<Salary>> GetEmployeeSalariesAsync(int employeeId);
        Task<Salary?> GetSalaryByMonthYearAsync(int employeeId, int month, int year);
    }
}
