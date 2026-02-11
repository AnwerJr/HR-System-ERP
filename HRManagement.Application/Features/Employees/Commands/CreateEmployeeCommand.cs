using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Employees.Commands
{
    public class CreateEmployeeCommand : IRequest<EmployeeDto>
    {
        public CreateEmployeeDto Employee { get; set; } = null!;
    }
}
