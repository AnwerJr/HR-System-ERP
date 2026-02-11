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
using HRManagement.Domain.Enums;
using MediatR;

namespace HRManagement.Application.Features.Leaves.Commands
{
    public class CreateLeaveCommandHandler : IRequestHandler<CreateLeaveCommand, LeaveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateLeaveCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LeaveDto> Handle(CreateLeaveCommand request, CancellationToken cancellationToken)
        {
            // Validate employee exists
            var employeeExists = await _unitOfWork.EmployeeRepository.ExistsAsync(request.Leave.EmployeeId);
            if (!employeeExists)
                throw new NotFoundException("Employee", request.Leave.EmployeeId);

            // Validate dates
            if (request.Leave.EndDate < request.Leave.StartDate)
                throw new BadRequestException("End date must be after start date");

            // Calculate total days
            var totalDays = (request.Leave.EndDate - request.Leave.StartDate).Days + 1;

            var leave = new Leave
            {
                EmployeeId = request.Leave.EmployeeId,
                LeaveType = request.Leave.LeaveType,
                StartDate = request.Leave.StartDate,
                EndDate = request.Leave.EndDate,
                TotalDays = totalDays,
                Reason = request.Leave.Reason,
                Status = LeaveStatus.Pending,
                CreatedDate = DateTime.UtcNow
            };

            var createdLeave = await _unitOfWork.LeaveRepository.AddAsync(leave);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveDto>(createdLeave);
        }
    }
}
