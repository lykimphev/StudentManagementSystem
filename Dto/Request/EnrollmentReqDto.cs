using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement_System.Dto.Request
{
    public class EnrollmentReqDto
    {
        public int Id { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int GradeId { get; set; }

        [Required]
        [Range (1, int.MaxValue)]
        public int StudentId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int PromotionId { get; set; }
    }
}
