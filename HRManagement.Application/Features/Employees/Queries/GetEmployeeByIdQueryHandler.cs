using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using HRManagement.Application.Exceptions;
using MediatR;

namespace HRManagement.Application.Features.Employees.Queries
{
    public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetEmployeeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetEmployeeWithDetailsAsync(request.Id);

            if (employee == null)
                throw new NotFoundException(nameof(employee), request.Id);

            return _mapper.Map<EmployeeDto>(employee);
        }
    }
}
