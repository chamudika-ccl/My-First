using New.DTOs;

namespace New.IServices
{
    public interface ISubjectService
    {
        Task InsertSubject(SubjectDtos.InsertSubjectDto dto);
        Task UpdateSubject(SubjectDtos.UpdateSubjectDto dto);
    }
}
