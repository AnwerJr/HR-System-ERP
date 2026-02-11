using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using HRManagement.Application.DTOs;
using HRManagement.Domain.Entities;

namespace HRManagement.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Employee Mappings
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));
            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<UpdateEmployeeDto, Employee>();

            // Department Mappings
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src =>
                    src.Manager != null ? $"{src.Manager.FirstName} {src.Manager.LastName}" : null))
                .ForMember(dest => dest.EmployeeCount, opt => opt.MapFrom(src => src.Employees.Count));

            // Attendance Mappings
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src =>
                    $"{src.Employee.FirstName} {src.Employee.LastName}"));

            // Leave Mappings
            CreateMap<Leave, LeaveDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src =>
                    $"{src.Employee.FirstName} {src.Employee.LastName}"));

            // Salary Mappings
            CreateMap<Salary, SalaryDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src =>
                    $"{src.Employee.FirstName} {src.Employee.LastName}"));
        }
    }
}
