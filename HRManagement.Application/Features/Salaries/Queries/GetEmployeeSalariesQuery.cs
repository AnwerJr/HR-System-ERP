using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Salaries.Queries
{
    public class GetEmployeeSalariesQuery : IRequest<List<SalaryDto>>
    {
        public int EmployeeId { get; set; }
    }
}
