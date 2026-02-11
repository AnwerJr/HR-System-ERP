using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.Exceptions;
using MediatR;

namespace HRManagement.Application.Features.Employees.Commands
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateEmployeeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(request.Employee.Id);

            if (employee == null)
                throw new NotFoundException(nameof(employee), request.Employee.Id);

            // Validate email uniqueness
            var isEmailUnique = await _unitOfWork.EmployeeRepository.IsEmailUniqueAsync(
                request.Employee.Email, request.Employee.Id);
            if (!isEmailUnique)
                throw new BadRequestException("Email already exists");

            _mapper.Map(request.Employee, employee);
            employee.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.EmployeeRepository.UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
