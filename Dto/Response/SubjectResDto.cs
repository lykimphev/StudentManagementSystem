namespace StudentManagement_System.Dto.Response
{
    public class SubjectResDto
    {
        public int Id { get; set; }
        public int SubjectGroupId { get; set; }
        public SubjectGroupResDto? SubjectGroup { get; set; }
        public string? Name { get; set; }
    }
}
