using System.ComponentModel.DataAnnotations;

namespace StudentManagement_System.Dto.Request
{
    public class GradeReqDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? EnglishName { get; set; }

        [Required]
        [StringLength(50)]
        public string? KhmerName { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int DegreeId { get; set; }
    }
}
