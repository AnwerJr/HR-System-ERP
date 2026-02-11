using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Domain.Entities;
using HRManagement.Domain.Enums;

namespace HRManagement.Application.Contracts.Persistence
{
    public interface ILeaveRepository : IGenericRepository<Leave>
    {
        Task<IReadOnlyList<Leave>> GetEmployeeLeavesAsync(int employeeId);
        Task<IReadOnlyList<Leave>> GetPendingLeavesAsync();
        Task<int> GetEmployeeLeaveDaysAsync(int employeeId, int year, LeaveType leaveType);
    }
}
