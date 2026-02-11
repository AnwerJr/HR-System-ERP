using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Application.Contracts.Persistence
{
    public interface IUnitOfWork : IDisposable
    {
        IEmployeeRepository EmployeeRepository { get; }
        IDepartmentRepository DepartmentRepository { get; }
        IAttendanceRepository AttendanceRepository { get; }
        ILeaveRepository LeaveRepository { get; }
        ISalaryRepository SalaryRepository { get; }

        Task<int> SaveChangesAsync();
    }
}
