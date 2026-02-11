using HRManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Application.Contracts.Persistence
{
    public interface IEmployeeRepository : IGenericRepository<Domain.Entities.Employee>
    {
        Task<IReadOnlyList<Employee>> GetEmployeesWithDepartmentsAsync();
        Task<Employee?> GetEmployeeWithDetailsAsync(int id);
        Task<bool> IsEmailUniqueAsync(string email, int? employeeId = null);
    }
}
