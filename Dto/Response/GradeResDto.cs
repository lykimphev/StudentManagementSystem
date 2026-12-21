namespace StudentManagement_System.Dto.Response
{
    public class GradeResDto
    {
        public int Id { get; set; }
        public string? EnglishName { get; set; }
        public string? KhmerName { get; set; }
        public int DegreeId { get; set; }
        public DegreeResDto? Degree { get; set; }
    }
}
