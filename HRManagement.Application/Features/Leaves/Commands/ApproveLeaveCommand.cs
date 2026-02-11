using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Leaves.Commands
{
    public class ApproveLeaveCommand : IRequest<Unit>
    {
        public ApproveLeaveDto ApproveLeave { get; set; } = null!;
    }
}
