using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using HRManagement.Application.Exceptions;
using HRManagement.Domain.Entities;
using MediatR;

namespace HRManagement.Application.Features.Employees.Commands
{
    public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateEmployeeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            // Validate email uniqueness
            var isEmailUnique = await _unitOfWork.EmployeeRepository.IsEmailUniqueAsync(request.Employee.Email);
            if (!isEmailUnique)
                throw new BadRequestException("Email already exists");

            // Map and create
            var employee = _mapper.Map<Employee>(request.Employee);
            employee.CreatedDate = DateTime.UtcNow;

            var createdEmployee = await _unitOfWork.EmployeeRepository.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<EmployeeDto>(createdEmployee);
        }
    }
}