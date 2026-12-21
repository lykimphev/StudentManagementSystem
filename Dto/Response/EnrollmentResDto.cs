namespace StudentManagement_System.Dto.Response
{
    public class EnrollmentResDto
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int GradeId { get; set; }
        public GradeResDto? Grade { get; set; }
        public int StudentId { get; set; }
        public StudentResDto? Student { get; set; }
        public int PromotionId { get; set; }
        public PromotionResDto? Promotion { get; set; }
    }
}
