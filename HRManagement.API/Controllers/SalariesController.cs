using HRManagement.Application.DTOs;
using HRManagement.Application.Features.Salaries.Commands;
using HRManagement.Application.Features.Salaries.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalariesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SalariesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/Salaries/employee/5
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<List<SalaryDto>>> GetEmployeeSalaries(int employeeId)
        {
            var query = new GetEmployeeSalariesQuery { EmployeeId = employeeId };
            var salaries = await _mediator.Send(query);
            return Ok(salaries);
        }

        // POST: api/Salaries/generate
        [HttpPost("generate")]
        public async Task<ActionResult<SalaryDto>> GenerateSalary([FromBody] CreateSalaryDto salaryDto)
        {
            var command = new GenerateSalaryCommand { Salary = salaryDto };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}