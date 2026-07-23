using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace StudentManagementAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
                return NotFound(new
                {
                    Message = $"Student with Id {id} not found."
                });

            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentCreateDto studentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = await _studentService.AddStudentAsync(studentDto);

            return CreatedAtAction(nameof(GetStudent),
                new { id = student.Id },
                student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto studentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = await _studentService.UpdateStudentAsync(id, studentDto);

            if (student == null)
                return NotFound(new
                {
                    Message = $"Student with Id {id} not found."
                });

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await _studentService.DeleteStudentAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    Message = $"Student with Id {id} not found."
                });

            return Ok(new
            {
                Message = "Student deleted successfully."
            });
        }
    }
}