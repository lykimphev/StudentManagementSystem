namespace StudentManagement_System.Dto.Response
{
    public class StudentResDto
    {
        public int Id { get; set; }
        public string? StudentCode { get; set; }
        public string? EnglishName { get; set; }
        public string? KhmerName { get; set; }
        public string? Gender { get; set; }
        public DateOnly DOB { get; set; }
        public string? Phone { get; set; }
        public string? POB { get; set; }
        public string? Major { get; set; }
        public string? Photo { get; set; }
    }
}
