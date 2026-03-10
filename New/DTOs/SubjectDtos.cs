namespace New.DTOs
{
    public class SubjectDtos
    {
        public class InsertSubjectDto
        {
            public string SubjectName { get; set; }
        }

        public class UpdateSubjectDto
        {
            public int SubjectId { get; set; }
            public string SubjectName { get; set; }
        }
    }
}
