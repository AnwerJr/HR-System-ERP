using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Employees.Commands
{
    public class UpdateEmployeeCommand : IRequest<Unit>
    {
        public UpdateEmployeeDto Employee { get; set; } = null!;
    }
}
