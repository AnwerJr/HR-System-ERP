using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.Contracts.Persistence;
using HRManagement.Domain.Entities;
using HRManagement.Domain.Enums;
using HRManagement.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace HRManagement.Persistence.Repositories
{
    public class LeaveRepository : GenericRepository<Leave>, ILeaveRepository
    {
        public LeaveRepository(HRDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Leave>> GetEmployeeLeavesAsync(int employeeId)
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Leave>> GetPendingLeavesAsync()
        {
            return await _context.Leaves
                .Include(l => l.Employee)
                .Where(l => l.Status == LeaveStatus.Pending)
                .OrderBy(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<int> GetEmployeeLeaveDaysAsync(int employeeId, int year, LeaveType leaveType)
        {
            return await _context.Leaves
                .Where(l => l.EmployeeId == employeeId
                    && l.LeaveType == leaveType
                    && l.StartDate.Year == year
                    && l.Status == LeaveStatus.Approved)
                .SumAsync(l => l.TotalDays);
        }
    }
}
