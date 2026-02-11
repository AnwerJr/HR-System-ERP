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
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(HRDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Employee>> GetEmployeesWithDepartmentsAsync()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .ToListAsync();
        }

        public async Task<Employee?> GetEmployeeWithDetailsAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Attendances)
                .Include(e => e.Leaves)
                .Include(e => e.Salaries)
                .Include(e => e.Contracts)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<bool> IsEmailUniqueAsync(string email, int? employeeId = null)
        {
            var exists = await _context.Employees
                .AnyAsync(e => e.Email == email && (!employeeId.HasValue || e.Id != employeeId.Value));

            return !exists;
        }
    }
}
