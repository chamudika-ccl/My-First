using New.DTOs;

namespace New.IRepositories
{
    public interface ISubjectRepository
    {
        Task InsertSubject(SubjectDtos.InsertSubjectDto dto);
        Task UpdateSubject(SubjectDtos.UpdateSubjectDto dto);
    }
}
