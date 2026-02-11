using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using MediatR;

namespace HRManagement.Application.Features.Salaries.Queries
{
    public class GetEmployeeSalariesQueryHandler : IRequestHandler<GetEmployeeSalariesQuery, List<SalaryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetEmployeeSalariesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SalaryDto>> Handle(GetEmployeeSalariesQuery request, CancellationToken cancellationToken)
        {
            var salaries = await _unitOfWork.SalaryRepository.GetEmployeeSalariesAsync(request.EmployeeId);
            return _mapper.Map<List<SalaryDto>>(salaries);
        }
    }
}
