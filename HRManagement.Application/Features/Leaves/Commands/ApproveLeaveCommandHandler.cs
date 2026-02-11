using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.Exceptions;
using HRManagement.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRManagement.Application.Features.Leaves.Commands
{
    public class ApproveLeaveCommandHandler : IRequestHandler<ApproveLeaveCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApproveLeaveCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(ApproveLeaveCommand request, CancellationToken cancellationToken)
        {
            var leave = await _unitOfWork.LeaveRepository.GetByIdAsync(request.ApproveLeave.LeaveId);

            if (leave == null)
                throw new NotFoundException("Leave", request.ApproveLeave.LeaveId);

            if (leave.Status != LeaveStatus.Pending)
                throw new BadRequestException("Leave has already been processed");

            leave.Status = request.ApproveLeave.IsApproved ? LeaveStatus.Approved : LeaveStatus.Rejected;
            leave.ApprovedBy = request.ApproveLeave.ApprovedBy;
            leave.ApprovedDate = DateTime.UtcNow;
            leave.RejectionReason = request.ApproveLeave.RejectionReason;
            leave.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.LeaveRepository.UpdateAsync(leave);
            await _unitOfWork.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
