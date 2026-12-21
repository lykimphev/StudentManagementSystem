namespace StudentManagement_System.Dto.Response
{
    public class ScoreResDto
    {
        public int Id { get; set; }
        public int SemesterId { get; set; }
        public SemesterResDto? Semester { get; set; }
        public string? Month { get; set; }
        public int StudentGroupId { get; set; }
        public StudentGroupResDto? StudentGroup { get; set; }
        public decimal Total { get; set; }
        public int SubjectId { get; set; }
        public SubjectResDto? Subject { get; set; }
    }
}
