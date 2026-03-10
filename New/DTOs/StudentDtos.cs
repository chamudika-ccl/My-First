namespace New.DTOs
{
    public class StudentDtos
    {
        public class InsertStudentDto
        { 
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string DateOfBirth { get; set; }
            public string City { get; set; }

        }
        public class UpdateStudentDto 
        {
            public int StudentId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string DateOfBirth { get; set; }
            public string City { get; set; }

        }
        public class StudentResponseDto
        {
            public int StudentId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string City { get; set; }
        }


    }
}
