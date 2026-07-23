using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Services.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetAllStudentsAsync();

        Task<StudentResponseDto?> GetStudentByIdAsync(int id);

        Task<StudentResponseDto> AddStudentAsync(StudentCreateDto studentDto);

        Task<StudentResponseDto?> UpdateStudentAsync(int id, StudentUpdateDto studentDto);

        Task<bool> DeleteStudentAsync(int id);
    }
}