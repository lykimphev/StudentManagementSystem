namespace StudentManagement_System.Dto.Response
{
    public class YearResDto
    {
        public int Id { get; set; }
        public string? YearNo { get; set; }
        public int PromotionId { get; set; }
        public PromotionResDto? Promotion {  get; set; }
        public int GradeId { get; set; }
        public GradeResDto? Grade { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
