using HRManagement.Application.DTOs;
using HRManagement.Application.Features.Employees.Commands;
using HRManagement.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var query = new GetAllEmployeesQuery();
            var employees = await _mediator.Send(query);
            return Ok(employees);
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]

        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var query = new GetEmployeeByIdQuery { Id = id };
            var employee = await _mediator.Send(query);
            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto employeeDto)
        {
            var command = new CreateEmployeeCommand { Employee = employeeDto };
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = result.Id }, result);
        }

        // PUT: api/Employees/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto employeeDto)
        {
            if (id != employeeDto.Id)
            {
                return BadRequest("Employee ID mismatch");
            }

            var command = new UpdateEmployeeCommand { Employee = employeeDto };
            await _mediator.Send(command);
            return NoContent();
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var command = new DeleteEmployeeCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
