using New.DTOs;
using System.Threading.Tasks;

namespace New.IRepositories
{
    public interface IStudentRepository
    {
        Task InsertStudent(StudentDtos.InsertStudentDto dto);
        Task UpdateStudent(StudentDtos.UpdateStudentDto dto);
        Task<List<StudentDtos.StudentResponseDto>> GetAllStudents();
        Task<StudentDtos.StudentResponseDto> GetStudentById(int id);
        Task<List<StudentDtos.StudentResponseDto>> GetStudentsOrderById();
    }
}

