using New.DTOs;
using System.Threading.Tasks;
using static New.DTOs.StudentDtos;

namespace New.IServices
{
    public interface IStudentService
    {
        Task InsertStudent(StudentDtos.InsertStudentDto dto);
        Task UpdateStudent(StudentDtos.UpdateStudentDto dto);
        Task<List<StudentDtos.StudentResponseDto>> GetAllStudents();
        Task<StudentDtos.StudentResponseDto> GetStudentById(int Id);
        Task<List<StudentResponseDto>> GetStudentsOrderById();
    }
}
