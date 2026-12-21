using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class YearReqDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string? YearNo { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int PromotionId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int GradeId { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }

        [Required] 
        public DateOnly EndDate { get; set; }
    }
}
