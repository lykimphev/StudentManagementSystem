using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class ScoreReqDto
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid semester.")]
        public int SemesterId { get; set; }

        [Required]
        [StringLength(30)]
        public string? Month { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid student group.")]
        public int StudentGroupId { get; set; }

        [Range(0, 1000, ErrorMessage = "Total must be between 0 and 1000.")]
        public decimal Total { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid subject.")]
        public int SubjectId { get; set; }
    }
}
