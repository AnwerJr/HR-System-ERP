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

namespace HRManagement.Application.Features.Salaries.Commands
{
    public class GenerateSalaryCommandHandler : IRequestHandler<GenerateSalaryCommand, SalaryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GenerateSalaryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SalaryDto> Handle(GenerateSalaryCommand request, CancellationToken cancellationToken)
        {
            // Check if employee exists
            var employee = await _unitOfWork.EmployeeRepository.GetByIdAsync(request.Salary.EmployeeId);
            if (employee == null)
                throw new NotFoundException("Employee", request.Salary.EmployeeId);

            // Check if salary already exists for this month
            var existingSalary = await _unitOfWork.SalaryRepository
                .GetSalaryByMonthYearAsync(request.Salary.EmployeeId, request.Salary.Month, request.Salary.Year);

            if (existingSalary != null)
                throw new BadRequestException($"Salary already exists for {request.Salary.Month}/{request.Salary.Year}");

            // Calculate net salary
            var netSalary = request.Salary.BasicSalary + request.Salary.Allowances - request.Salary.Deductions;

            var salary = new Salary
            {
                EmployeeId = request.Salary.EmployeeId,
                Month = request.Salary.Month,
                Year = request.Salary.Year,
                BasicSalary = request.Salary.BasicSalary,
                Allowances = request.Salary.Allowances,
                Deductions = request.Salary.Deductions,
                NetSalary = netSalary,
                PaymentDate = new DateTime(request.Salary.Year, request.Salary.Month, DateTime.DaysInMonth(request.Salary.Year, request.Salary.Month)),
                IsPaid = false,
                CreatedDate = DateTime.UtcNow
            };

            var createdSalary = await _unitOfWork.SalaryRepository.AddAsync(salary);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<SalaryDto>(createdSalary);
        }
    }
}

