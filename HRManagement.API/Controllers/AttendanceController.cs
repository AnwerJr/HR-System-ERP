using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using HRManagement.Domain.Entities;
using HRManagement.Domain.Enums;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AttendanceController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: api/Attendance/employee/5
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<List<AttendanceDto>>> GetEmployeeAttendance(
            int employeeId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var start = startDate ?? DateTime.Now.AddMonths(-1);
            var end = endDate ?? DateTime.Now;

            var attendance = await _unitOfWork.AttendanceRepository
                .GetEmployeeAttendanceAsync(employeeId, start, end);

            var attendanceDto = _mapper.Map<List<AttendanceDto>>(attendance);
            return Ok(attendanceDto);
        }

        // POST: api/Attendance/checkin
        [HttpPost("checkin")]
        public async Task<ActionResult> CheckIn([FromBody] int employeeId)
        {
            var today = DateTime.Now.Date;
            var existing = await _unitOfWork.AttendanceRepository
                .GetTodayAttendanceAsync(employeeId, today);

            if (existing != null)
                return BadRequest("Already checked in today");

            var attendance = new Attendance
            {
                EmployeeId = employeeId,
                Date = today,
                CheckInTime = DateTime.Now.TimeOfDay,
                Status = AttendanceStatus.Present,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.AttendanceRepository.AddAsync(attendance);
            await _unitOfWork.SaveChangesAsync();

            return Ok("Check-in successful");
        }

        // POST: api/Attendance/checkout
        [HttpPost("checkout")]
        public async Task<ActionResult> CheckOut([FromBody] int employeeId)
        {
            var today = DateTime.Now.Date;
            var attendance = await _unitOfWork.AttendanceRepository
                .GetTodayAttendanceAsync(employeeId, today);

            if (attendance == null)
                return BadRequest("No check-in found for today");

            if (attendance.CheckOutTime != null)
                return BadRequest("Already checked out today");

            attendance.CheckOutTime = DateTime.Now.TimeOfDay;
            attendance.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.AttendanceRepository.UpdateAsync(attendance);
            await _unitOfWork.SaveChangesAsync();

            return Ok("Check-out successful");
        }
    }
}