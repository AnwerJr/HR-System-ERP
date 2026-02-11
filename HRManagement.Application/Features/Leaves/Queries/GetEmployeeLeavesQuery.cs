using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Leaves.Queries
{
    public class GetEmployeeLeavesQuery : IRequest<List<LeaveDto>>
    {
        public int EmployeeId { get; set; }
    }
}
