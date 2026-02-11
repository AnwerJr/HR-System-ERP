using HRManagement.Application.DTOs;
using HRManagement.Application.Features.Leaves.Commands;
using HRManagement.Application.Features.Leaves.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeavesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LeavesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/Leaves/pending
        [HttpGet("pending")]
        public async Task<ActionResult<List<LeaveDto>>> GetPendingLeaves()
        {
            var leaves = await _mediator.Send(new GetPendingLeavesQuery());
            return Ok(leaves);
        }

        // GET: api/Leaves/employee/5
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<List<LeaveDto>>> GetEmployeeLeaves(int employeeId)
        {
            var query = new GetEmployeeLeavesQuery { EmployeeId = employeeId };
            var leaves = await _mediator.Send(query);
            return Ok(leaves);
        }

        // POST: api/Leaves
        [HttpPost]
        public async Task<ActionResult<LeaveDto>> CreateLeave([FromBody] CreateLeaveDto leaveDto)
        {
            var command = new CreateLeaveCommand { Leave = leaveDto };
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetEmployeeLeaves), new { employeeId = result.EmployeeId }, result);
        }

        // PUT: api/Leaves/approve
        [HttpPut("approve")]
        public async Task<ActionResult> ApproveLeave([FromBody] ApproveLeaveDto approveLeaveDto)
        {
            var command = new ApproveLeaveCommand { ApproveLeave = approveLeaveDto };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}