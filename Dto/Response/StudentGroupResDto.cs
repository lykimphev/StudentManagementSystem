namespace StudentManagement_System.Dto.Response
{
    public class StudentGroupResDto
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public GroupResDto? Group { get; set; }
        public int StudentId { get; set; }
        public StudentResDto? Student { get; set; }
    }
}
