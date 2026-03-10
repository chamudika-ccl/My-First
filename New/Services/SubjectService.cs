using New.DTOs;
using New.IRepositories;
using New.IServices;

namespace New.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repository;

        public SubjectService(ISubjectRepository repository)
        {
            _repository = repository;
        }

        public async Task InsertSubject(SubjectDtos.InsertSubjectDto dto)
        {
            await _repository.InsertSubject(dto);
        }

        public async Task UpdateSubject(SubjectDtos.UpdateSubjectDto dto)
        {
            await _repository.UpdateSubject(dto);
        }
    }
}

