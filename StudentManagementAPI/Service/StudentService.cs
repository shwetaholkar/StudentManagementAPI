using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories.Interfaces;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllStudentsAsync()
        {
            var students = await _studentRepository.GetAllAsync();

            return students.Select(s => new StudentResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Age = s.Age,
                Course = s.Course,
                CreatedDate = s.CreatedDate
            });
        }

        public async Task<StudentResponseDto?> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Course = student.Course,
                CreatedDate = student.CreatedDate
            };
        }

        public async Task<StudentResponseDto> AddStudentAsync(StudentCreateDto studentDto)
        {
            var student = new Student
            {
                Name = studentDto.Name,
                Email = studentDto.Email,
                Age = studentDto.Age,
                Course = studentDto.Course,
                CreatedDate = DateTime.Now
            };

            var createdStudent = await _studentRepository.AddAsync(student);

            return new StudentResponseDto
            {
                Id = createdStudent.Id,
                Name = createdStudent.Name,
                Email = createdStudent.Email,
                Age = createdStudent.Age,
                Course = createdStudent.Course,
                CreatedDate = createdStudent.CreatedDate
            };
        }

        public async Task<StudentResponseDto?> UpdateStudentAsync(int id, StudentUpdateDto studentDto)
        {
            var student = new Student
            {
                Id = id,
                Name = studentDto.Name,
                Email = studentDto.Email,
                Age = studentDto.Age,
                Course = studentDto.Course
            };

            var updatedStudent = await _studentRepository.UpdateAsync(student);

            if (updatedStudent == null)
                return null;

            return new StudentResponseDto
            {
                Id = updatedStudent.Id,
                Name = updatedStudent.Name,
                Email = updatedStudent.Email,
                Age = updatedStudent.Age,
                Course = updatedStudent.Course,
                CreatedDate = updatedStudent.CreatedDate
            };
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _studentRepository.DeleteAsync(id);
        }
    }
}