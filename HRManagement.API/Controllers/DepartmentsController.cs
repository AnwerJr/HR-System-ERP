using HRManagement.Application.Contracts.Persistence;
using HRManagement.Application.DTOs;
using HRManagement.Domain.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DepartmentsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET: api/Departments
        [HttpGet]
        public async Task<ActionResult<List<DepartmentDto>>> GetAllDepartments()
        {
            var departments = await _unitOfWork.DepartmentRepository.GetAllAsync();
            var departmentsDto = _mapper.Map<List<DepartmentDto>>(departments);
            return Ok(departmentsDto);
        }

        // GET: api/Departments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
        {
            var department = await _unitOfWork.DepartmentRepository.GetDepartmentWithEmployeesAsync(id);

            if (department == null)
                return NotFound(new { message = $"Department with id {id} not found" });

            var departmentDto = _mapper.Map<DepartmentDto>(department);
            return Ok(departmentDto);
        }

        // POST: api/Departments
        [HttpPost]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] CreateDepartmentDto departmentDto)
        {
            // Validate ManagerId if provided
            if (departmentDto.ManagerId.HasValue)
            {
                var managerExists = await _unitOfWork.EmployeeRepository.ExistsAsync(departmentDto.ManagerId.Value);
                if (!managerExists)
                {
                    return BadRequest(new { message = "Manager not found" });
                }
            }

            // Create new department entity
            var department = new Department
            {
                Name = departmentDto.Name,
                Description = departmentDto.Description,
                ManagerId = departmentDto.ManagerId,
                CreatedDate = DateTime.UtcNow
            };

            // Add to database
            await _unitOfWork.DepartmentRepository.AddAsync(department);
            await _unitOfWork.SaveChangesAsync();

            // Map to DTO for response
            var createdDepartmentDto = _mapper.Map<DepartmentDto>(department);

            // Return 201 Created with location header
            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, createdDepartmentDto);
        }

        // PUT: api/Departments/5
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto departmentDto)
        {
            // Validate ID match
            if (id != departmentDto.Id)
            {
                return BadRequest(new { message = "Department ID mismatch" });
            }

            // Get existing department
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound(new { message = $"Department with id {id} not found" });
            }

            // Validate ManagerId if provided
            if (departmentDto.ManagerId.HasValue)
            {
                var managerExists = await _unitOfWork.EmployeeRepository.ExistsAsync(departmentDto.ManagerId.Value);
                if (!managerExists)
                {
                    return BadRequest(new { message = "Manager not found" });
                }
            }

            // Update properties
            department.Name = departmentDto.Name;
            department.Description = departmentDto.Description;
            department.ManagerId = departmentDto.ManagerId;
            department.ModifiedDate = DateTime.UtcNow;

            // Save changes
            await _unitOfWork.DepartmentRepository.UpdateAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Departments/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            // Get department
            var department = await _unitOfWork.DepartmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound(new { message = $"Department with id {id} not found" });
            }

            // Check if department has employees
            var departmentWithEmployees = await _unitOfWork.DepartmentRepository.GetDepartmentWithEmployeesAsync(id);
            if (departmentWithEmployees != null && departmentWithEmployees.Employees.Any())
            {
                return BadRequest(new { message = "Cannot delete department with employees. Please reassign or remove employees first." });
            }

            // Soft delete
            department.IsDeleted = true;
            department.ModifiedDate = DateTime.UtcNow;

            await _unitOfWork.DepartmentRepository.UpdateAsync(department);
            await _unitOfWork.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }
    }
}