using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Salaries.Commands
{
    public class GenerateSalaryCommand : IRequest<SalaryDto>
    {
        public CreateSalaryDto Salary { get; set; } = null!;
    }
}

