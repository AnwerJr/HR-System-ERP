using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Leaves.Queries
{
    public class GetEmployeeLeavesQueryHandler : IRequestHandler<GetEmployeeLeavesQuery, List<LeaveDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetEmployeeLeavesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<LeaveDto>> Handle(GetEmployeeLeavesQuery request, CancellationToken cancellationToken)
        {
            var leaves = await _unitOfWork.LeaveRepository.GetEmployeeLeavesAsync(request.EmployeeId);
            return _mapper.Map<List<LeaveDto>>(leaves);
        }
    }
}
