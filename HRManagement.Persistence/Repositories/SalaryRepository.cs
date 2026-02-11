using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.Contracts.Persistence;
using HRManagement.Domain.Entities;
using HRManagement.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace HRManagement.Persistence.Repositories
{
    public class SalaryRepository : GenericRepository<Salary>, ISalaryRepository
    {
        public SalaryRepository(HRDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Salary>> GetEmployeeSalariesAsync(int employeeId)
        {
            return await _context.Salaries
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.Year)
                .ThenByDescending(s => s.Month)
                .ToListAsync();
        }

        public async Task<Salary?> GetSalaryByMonthYearAsync(int employeeId, int month, int year)
        {
            return await _context.Salaries
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId
                    && s.Month == month
                    && s.Year == year);
        }
    }
}
