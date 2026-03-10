using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New.Data;
using New.DTOs;
using New.IRepositories;
using static New.DTOs.StudentDtos;

namespace New.Respositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task InsertStudent(StudentDtos.InsertStudentDto dto)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC insert_student @FirstName, @LastName, @DateOfBirth, @City",
                new SqlParameter("@FirstName", dto.FirstName),
                new SqlParameter("@LastName", dto.LastName),
                new SqlParameter("@DateOfBirth", dto.DateOfBirth),
                new SqlParameter("@City", dto.City)
            );
        }

        public async Task UpdateStudent(StudentDtos.UpdateStudentDto dto)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC Update_student @StudentId, @FirstName, @LastName, @DateOfBirth, @City",
                new SqlParameter("@StudentId", dto.StudentId),
                new SqlParameter("@FirstName", dto.FirstName),
                new SqlParameter("@LastName", dto.LastName),
                new SqlParameter("@DateOfBirth", dto.DateOfBirth),
                new SqlParameter("@City", dto.City)
            );
        }

        public async Task<List<StudentDtos.StudentResponseDto>> GetAllStudents()
        {
            return await _context.Set<StudentDtos.StudentResponseDto>()
                .FromSqlRaw("EXEC select_all_students")
                .ToListAsync();
        }

        public async Task<StudentDtos.StudentResponseDto> GetStudentById(int id)
        {
            var result = await _context.Set<StudentDtos.StudentResponseDto>()
                .FromSqlRaw("EXEC select_student_by_id @StudentId",
                new SqlParameter("@StudentId", id))
                .ToListAsync();

            return result.FirstOrDefault();
        }
        public async Task<List<StudentResponseDto>> GetStudentsOrderById()
        {
            return await _context.Set<StudentResponseDto>()
                .FromSqlRaw("EXEC select_students_orderby_id ")
                .ToListAsync();
        }

    }

}
