using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.Contracts.Persistence;
using HRManagement.Persistence.Context;

namespace HRManagement.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HRDbContext _context;
        private IEmployeeRepository? _employeeRepository;
        private IDepartmentRepository? _departmentRepository;
        private IAttendanceRepository? _attendanceRepository;
        private ILeaveRepository? _leaveRepository;
        private ISalaryRepository? _salaryRepository;

        public UnitOfWork(HRDbContext context)
        {
            _context = context;
        }

        public IEmployeeRepository EmployeeRepository =>
            _employeeRepository ??= new EmployeeRepository(_context);

        public IDepartmentRepository DepartmentRepository =>
            _departmentRepository ??= new DepartmentRepository(_context);

        public IAttendanceRepository AttendanceRepository =>
            _attendanceRepository ??= new AttendanceRepository(_context);

        public ILeaveRepository LeaveRepository =>
            _leaveRepository ??= new LeaveRepository(_context);

        public ISalaryRepository SalaryRepository =>
            _salaryRepository ??= new SalaryRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
