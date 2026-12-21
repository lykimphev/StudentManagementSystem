using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class SemesterReqDto
    {
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string? SemesterNo { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int YearId { get; set; }
    }
}
