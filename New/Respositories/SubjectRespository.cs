using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New.Data;
using New.DTOs;
using New.IRepositories;

namespace New.Respositories
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly AppDbContext _context;

        public SubjectRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task InsertSubject(SubjectDtos.InsertSubjectDto dto)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC insertsubject @SubjectName",
                new SqlParameter("@SubjectName", dto.SubjectName)
            );
        }

        public async Task UpdateSubject(SubjectDtos.UpdateSubjectDto dto)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC updatesubject @SubjectId, @SubjectName",
                new SqlParameter("@SubjectId", dto.SubjectId),
                new SqlParameter("@SubjectName", dto.SubjectName)
            );
        }
    }
}
