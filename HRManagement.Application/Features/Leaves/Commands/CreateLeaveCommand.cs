using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Leaves.Commands
{
    public class CreateLeaveCommand : IRequest<LeaveDto>
    {
        public CreateLeaveDto Leave { get; set; } = null!;
    }
}
