namespace StudentManagement_System.Dto.Response
{
    public class SemesterResDto
    {
        public int Id { get; set; }
        public string? SemesterNo { get; set; }
        public int YearId { get; set; }
        public YearResDto? Year { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
