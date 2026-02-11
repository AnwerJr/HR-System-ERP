using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Domain.Entities;

namespace HRManagement.Application.Contracts.Persistence
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IReadOnlyList<Attendance>> GetEmployeeAttendanceAsync(int employeeId, DateTime startDate, DateTime endDate);
        Task<Attendance?> GetTodayAttendanceAsync(int employeeId, DateTime date);
    }
}