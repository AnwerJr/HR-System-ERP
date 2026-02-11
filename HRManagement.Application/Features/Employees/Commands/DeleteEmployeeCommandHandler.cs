using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.Exceptions;
using MediatR;

namespace HRManagement.Application.Features.Employees.Commands
{
    public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEmployeeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(request.Id);

            if (employee == null)
                throw new NotFoundException(nameof(employee), request.Id);

            employee.IsDeleted = true;
            employee.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.EmployeeRepository.UpdateAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
