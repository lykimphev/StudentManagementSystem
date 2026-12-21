namespace StudentManagement_System.Dto.Response
{
    public class PromotionResDto
    {
        public int Id { get; set; }
        public string? PromotionNo { get; set; }
        public int DegreeId { get; set; }
        public DegreeResDto? Degree { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
